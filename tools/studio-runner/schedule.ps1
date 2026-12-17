[CmdletBinding()]
param([ValidateSet('Start','CrashTest','Status','Remove','BootProbe','DisableBootProbe')][string]$Mode='Status')
$ErrorActionPreference='Stop'
$base='D:\Ca_Nhan\StudioRunner\bridge02'
$probe=$Mode -in 'BootProbe','DisableBootProbe'
$name=if($probe){'TanTu-Studio-Bridge-02-BootProbe'}else{'TanTu-Studio-Bridge-02'}
$runner=Join-Path $PSScriptRoot 'runner.py'
$supervisor=Join-Path $PSScriptRoot 'supervisor.py'
$boot=Join-Path $PSScriptRoot 'boot_probe.py'
$py=(Get-Command python.exe).Source
$old=Get-ScheduledTask -TaskName $name -ErrorAction SilentlyContinue
if($Mode -eq 'Status'){
    if($old){Get-ScheduledTaskInfo -TaskName $name|Select-Object LastRunTime,LastTaskResult,NextRunTime}
    & $py -E -s -X utf8 $runner status
    return
}
$watchArgs='-E -s -X utf8 "'+$supervisor+'" watch'
$crashArgs='-E -s -X utf8 "'+$supervisor+'" crash-test'
$bootArgs='-E -s -X utf8 "'+$boot+'" check'
if($Mode -in 'Remove','DisableBootProbe'){
    if(!$old){return}
    if($old.State -eq 'Running'){throw 'Pause and wait for exit first'}
    if($old.Actions.Count -ne 1 -or $old.Actions.Execute -ne $py -or $old.Actions.Arguments -notin @($watchArgs,$crashArgs,$bootArgs)){throw 'Task path mismatch'}
    Unregister-ScheduledTask -TaskName $name -Confirm:$false
    return
}
if($old){throw 'Existing task. Inspect first.'}
if((Test-Path "$base\STOP") -or (Test-Path "$base\PAUSE")){throw 'Paused or stopped'}
$state=Get-Content "$base\checkpoint.json" -Raw | ConvertFrom-Json
$head=git -C $PSScriptRoot rev-parse HEAD
if($LASTEXITCODE -or $head -ne $state.sha){throw 'Source revision mismatch'}
$dirty=git -C $PSScriptRoot status --porcelain -- .
if($LASTEXITCODE -or $dirty){throw 'Runner directory is not clean'}
if($probe){
    & $py -E -s -X utf8 $boot arm
    if($LASTEXITCODE){throw 'Closed batch required'}
    $end=(Get-Date).AddHours(24)
    $arguments=$bootArgs
    $minutes=4
}else{
    $end=[DateTimeOffset]::FromUnixTimeSeconds([long]$state.until).LocalDateTime
    if($end -le (Get-Date) -or $end -gt (Get-Date).AddMinutes(31) -or $state.calls -ge 2){throw 'No active budget'}
    $arguments=if($Mode -eq 'CrashTest'){$crashArgs}else{$watchArgs}
    $minutes=31
}
$action=New-ScheduledTaskAction -Execute $py -Argument $arguments -WorkingDirectory $base
$who=[Security.Principal.WindowsIdentity]::GetCurrent().Name
$principal=New-ScheduledTaskPrincipal -UserId $who -LogonType Interactive -RunLevel Limited
$trigger=New-ScheduledTaskTrigger -AtLogOn -User $who
$trigger.EndBoundary=$end.ToString('s')
$settings=New-ScheduledTaskSettingsSet -ExecutionTimeLimit (New-TimeSpan -Minutes $minutes) -MultipleInstances IgnoreNew -AllowStartIfOnBatteries -DeleteExpiredTaskAfter (New-TimeSpan -Minutes 5)
Register-ScheduledTask -TaskName $name -Action $action -Trigger $trigger -Settings $settings -Principal $principal -Description 'Bounded Studio Bridge 02 smoke. Limited user, one retry.'|Select-Object TaskName,State
if(!$probe){Start-ScheduledTask -TaskName $name}
