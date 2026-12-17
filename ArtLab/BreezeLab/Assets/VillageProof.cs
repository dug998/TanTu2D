using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public sealed partial class Village {
 string proofDir;
 IEnumerator Snap(string tag){
  for(int i=0;i<4;i++)yield return null;
  yield return new WaitForEndOfFrame();
  var img=ScreenCapture.CaptureScreenshotAsTexture();
  File.WriteAllBytes(Path.Combine(proofDir,tag+".png"),img.EncodeToPNG());
  Destroy(img);
 }
 IEnumerator Proof(){
  proofDir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../BreezeQA"));
  Directory.CreateDirectory(proofDir);
  for(int i=0;i<18;i++)yield return null;
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-tour")>=0){yield return Film();yield break;}
  var log=new List<string>();
  log.Add($"size {Screen.width} x {Screen.height} mask {mask.Length} spawn {Valid(hero)}");
  log.Add($"Static cliffs {banks.Count}, shader supported {landMaterials[0].shader.isSupported}, shader {landMaterials[0].shader.name}");
  yield return Snap("Entry");
  V[] stops={new V(1160,1370),new V(1635,1340),new V(2050,1380),new V(2395,1360),new V(3040,1370),new V(3320,694),new V(2570,657),new V(3040,1370),new V(3480,2030),new V(2274,2020),new V(1160,2034),new V(1635,1340),new V(1232,593),new V(1160,2034)};
  int leg=0;
  foreach(var g in stops){
   var t=System.Diagnostics.Stopwatch.StartNew();
   Route(g);t.Stop();int n=0;var start=hero;
   while(travel&&n++<3000)Drive(1f/60,V.zero);
   for(int i=0;i<48;i++)Drive(1f/60,V.zero);
   log.Add($"leg {leg} {start} -> {g} reached {hero} {(D(hero,g)<1?"PASS":"FAIL")} time_ms {t.Elapsed.TotalMilliseconds:F2} ticks {n}");
   if(leg==0)yield return Snap("Lane");
   if(leg==1){
    for(int i=0;i<3;i++){
     Size(i);zoom=zoomGoal;cam=ClampCam(hero-new V(0,37));RenderStep(0);
     yield return Snap(new[]{"ZoomA","Market","ZoomC"}[i]);
    }
    Size(1);zoom=zoomGoal;
   }
   if(leg==3)yield return Snap("Bridge");
   if(leg==4)yield return Snap("Pharmacy");
   if(leg==6)yield return Snap("Wheel");
   if(leg==12)yield return Snap("Hall");
   leg++;
  }
  ResetRun();float deviation=0;
  for(int i=0;i<250;i++){float x=hero.x;Drive(1f/60,Cardinal(true,false,false,false));deviation=Max(Abs(hero.x-x),deviation);}
  log.Add($"W stair key end {hero}, deviation {deviation}, pass {hero.y<1450}");
  V fixedCam=cam;
  for(int i=0;i<150;i++)Drive(1f/60,V.zero);
  fixedCam=cam;
  for(int i=0;i<240;i++)Drive(1f/60,V.zero);
  log.Add($"idle cam drift {D(cam,fixedCam):F6}");
  ResetRun();
  for(int f=1;f<=3;f++){
   Mode(f);V old=hero;for(int j=0;j<60;j++)Drive(1f/60,V.right);
   log.Add($"form {form} distance in 1s {D(old,hero):F1}");
   ResetRun();
  }
  Mode(1);Route(new V(2280,1220));for(int j=0;j<700&&travel;j++)Drive(1f/60,V.zero);
  Mode(0);log.Add($"water landing refused {form==1&&!Ground(hero)}");ResetRun();
  Action(7);for(int j=0;j<25;j++)Drive(1f/60,V.zero);
  log.Add($"dash distance {hero.x-1160:F2}");
  var ms=new List<float>();ResetRun();Route(new V(2040,1380));
  for(int i=0;i<330;i++){
   yield return null;Drive(Min(Time.deltaTime,.0667f),V.zero);
   if(i>=30)ms.Add(Time.unscaledDeltaTime*1000);
  }
  ms.Sort();log.Add($"300 frames p50 {ms[150]:F2} p95 {ms[284]:F2} p99 {ms[296]:F2} max {ms[299]:F2} ms");
  var rng=new System.Random(8410);int missed=0,noPath=0,stalled=0;float worst=0;var routeTimes=new List<float>();
  for(int i=0;i<10000;i++){
   if(i%250==0)yield return null;
   V a,g;
   do{a=new V(rng.Next(128,W-128),rng.Next(256,H-128));}while(!Ground(a));
   do{g=a+new V(rng.Next(-630,631),rng.Next(-350,351));}while(!Ground(g));
   hero=a;
   var timer=System.Diagnostics.Stopwatch.StartNew();Route(g);timer.Stop();
   float lag=(float)timer.Elapsed.TotalMilliseconds;worst=Max(worst,lag);routeTimes.Add(lag);
   if(!travel){noPath++;if(noPath<=4)log.Add($"noPath {a} {g}");continue;}
   int n=0;
   while(travel&&n++<3200)MoveHero(1f/60,V.zero);
   if(D(hero,g)>1){missed++;if(missed<=4)log.Add($"missed {a} {g} -> {hero}");}
  }
  routeTimes.Sort();log.Add($"10000 seeded local valid clicks. noPath {noPath}, missed {missed}, p95_ms {routeTimes[9499]:F3}, p99_ms {routeTimes[9899]:F3}, max_ms {worst:F3}");
  V[] corners={new V(1354,1527),new V(963,1736),new V(1327,1367),new V(2620,1390),new V(2603,1942),new V(1310,2013)};
  foreach(V a in corners)for(int i=0;i<8;i++){
   if(!Valid(a))continue;
   hero=a;velocity=V.zero;V prev=hero,last=hero;
   for(int j=0;j<120;j++){
    MoveHero(1f/60,new V(Cos(i*PI/4),Sin(i*PI/4)));
    if(D(prev,hero)<.1f&&D(last,hero)>1)stalled++;
    prev=last;last=hero;
   }
  }
  ResetRun();hero=new V(1635,1340);cam=ClampCam(hero-new V(0,37));
  Prop trader=people.Find(p=>p.kind=="Hawker"&&p.anchor.x<2000);
  for(int n=0;n<30;n++)Drive(1f/60,V.zero);
  float idleX=trader.image.transform.position.x;
  for(int n=0;n<300;n++)Drive(1f/60,V.zero);
  log.Add($"Nearby market NPC horizontal drift in 5s {Abs(trader.image.transform.position.x-idleX):F4}");
  int moved=0;
  foreach(var bank in banks)if(bank.position!=Vector3.zero||bank.rotation!=Quaternion.identity)moved++;
  log.Add($"Static cliff transform changes {moved}");
  log.Add($"Corner 2-frame reversals >1px {stalled}");ResetRun();
  File.WriteAllLines(Path.Combine(proofDir,"proof.txt"),log);
  full=true;player.enabled=buddy.enabled=shade.enabled=petShade.enabled=false;
  foreach(var p in dynamicProps){p.image.color=Color.white;if(p.roof)p.roof.color=Color.white;}
  float rw=W*9f/(16*H);lens.rect=new Rect((1-rw)/2,0,rw,1);lens.orthographicSize=H/2;lens.transform.position=new Vector3(W/2,-H/2,-10);
  yield return Snap("Overview");
  Application.Quit();
 }
 IEnumerator Film(){
  ResetRun();time=0;var log=new List<string>();
  V[] stops={new V(1160,1412),new V(1635,1340),new V(2050,1380),new V(2395,1360),new V(3070,1360),new V(3320,694),new V(2570,657),new V(3320,702),new V(3320,1383),new V(2660,1383),new V(2050,1380)};
  int index=0,wait=480;bool arrived=false;var end=new WaitForEndOfFrame();
  float maxDrift=0;
  V last=cam;
  for(int i=0;i<2304;i++){
   if(!travel&&arrived){
    arrived=false;
    wait=index==2||index==7?530:6;
    log.Add($"Arrival {i} {hero}, wait {wait}");
   }
   if(!travel&&wait--<=0&&index<stops.Length){
    Route(stops[index]);log.Add($"{i} from {hero} to {stops[index]} route {travel}");index++;arrived=true;
   }
   Drive(1f/48,V.zero);Drive(1f/48,V.zero);
   if(!travel&&wait>=0&&wait<480&&(index==0||index==2||index==7))maxDrift=Max(maxDrift,D(cam,last));
   last=cam;
   yield return end;
   var shot=ScreenCapture.CaptureScreenshotAsTexture();
   File.WriteAllBytes(Path.Combine(proofDir,"../tmp/bfilm/"+i.ToString("D4")+".jpg"),shot.EncodeToJPG(95));Destroy(shot);
  }
  log.Add($"max settled idle camera step {maxDrift:F6}");
  File.WriteAllLines(Path.Combine(proofDir,"film.txt"),log);Application.Quit();
 }
}
