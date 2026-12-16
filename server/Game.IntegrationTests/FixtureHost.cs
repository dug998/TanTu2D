using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text.Json;
using System.Text.RegularExpressions;
using MySqlConnector;

namespace Game.IntegrationTests;

// The Python child owns all mysqld handles and the authenticated shutdown session.
// Stdio is a private control channel. Never forward either stream to a test logger.
internal sealed class FixtureHost : IAsyncDisposable
{
    private readonly Process child;
    private readonly StreamWriter input;
    private readonly StreamReader output;

    private static string Source([CallerFilePath] string file = "") => Path.GetDirectoryName(file)!;

    public FixtureHost()
    {
        if (!OperatingSystem.IsWindows() || Environment.GetEnvironmentVariable("TANTU_00B2") != "two-cycles")
            throw new InvalidOperationException("Requires explicit Windows fixture authorization");
        string python = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            @"Programs\Python\Python312\python.exe");
        var start = new ProcessStartInfo(python, "-I -B fixture.py")
        {
            WorkingDirectory = Source(), UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true
        };
        start.Environment.Clear();
        foreach (var key in new[] { "SystemRoot", "WINDIR", "SYSTEMDRIVE", "COMSPEC",
                                    "NUMBER_OF_PROCESSORS", "PROCESSOR_ARCHITECTURE" })
            start.Environment[key] = Environment.GetEnvironmentVariable(key);
        start.Environment["TEMP"] = start.Environment["TMP"] = @"D:\Ca_Nhan\PRD00B_work\tmp";
        using var user = WindowsIdentity.GetCurrent();
        child = Process.Start(start)!;
        _ = child.StandardError.BaseStream.CopyToAsync(Stream.Null);
        input = child.StandardInput;
        output = child.StandardOutput;
        input.WriteLine(user.User!.Value);
    }

    private async Task<string> Read(int seconds) =>
        await output.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(seconds))
        ?? throw new InvalidOperationException("Fixture stopped. Inspect sanitized cycles.jsonl");

    public async Task<Endpoint> Next()
    {
        var t = JsonSerializer.Deserialize<Endpoint>(await Read(320))!;
        await Verify(t);
        return t;
    }

    public async Task Verify(Endpoint target)
    {
        input.WriteLine("verify");
        if (await Read(15) != "owned" || !target.CaMatches())
            throw new InvalidOperationException("Lost fixture identity");
    }

    public async Task Complete(bool last)
    {
        input.WriteLine("done");
        if (await Read(90) != "clean") throw new InvalidOperationException("Teardown failed");
        if (!last) return;
        if (await Read(10) != "finished") throw new InvalidOperationException("Incomplete cycles");
        input.Close();
        await child.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(30));
        if (child.ExitCode != 0) throw new InvalidOperationException("Fixture exit");
    }

    public async ValueTask DisposeAsync()
    {
        // EOF also tells the owner to abort and enter finally on a failed assertion.
        try
        {
            input.Close();
            await child.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(330));
        }
        finally { child.Dispose(); }
    }
}

internal sealed class Endpoint
{
    public string Nonce { get; init; }
    public uint Port { get; init; }
    public int Pid { get; init; }
    public string User { get; init; }
    public string Secret { get; init; }
    public string Uuid { get; init; }
    public string CaHash { get; init; }
    public string Database => "tantu_test_" + Nonce;
    public string Data => Path.Combine(@"D:\Ca_Nhan\PRD00B_work\fixtures", Nonce, "data");
    private string Ca => Path.Combine(Data, "ca.pem");

    public bool CaMatches() => Regex.IsMatch(Nonce, @"\A[a-f0-9]{32}\z") &&
        Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Ca))).Equals(CaHash, StringComparison.OrdinalIgnoreCase);

    public MySqlConnectionStringBuilder Options() => new()
    {
        Server = "127.0.0.1", Port = Port, Database = Database, UserID = User, Password = Secret,
        ConnectionProtocol = MySqlConnectionProtocol.Sockets, Pooling = false, AllowLoadLocalInfile = false,
        SslMode = MySqlSslMode.VerifyCA, SslCa = Ca, ConnectionTimeout = 8, DefaultCommandTimeout = 15
    };

    public T Guard<T>(MySqlConnectionStringBuilder options, int owner, Func<string,T> create)
    {
        if (!Regex.IsMatch(Nonce, @"\A[a-f0-9]{32}\z") || Port is <= 1024 or > 65535 or 3306 ||
            Pid <= 0 || owner != Pid || options.ConnectionString != Options().ConnectionString)
            throw new InvalidOperationException("Rejected fixture route");
        return create(options.ConnectionString);
    }
}
