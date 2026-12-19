using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab74.Tests;

public sealed class TestSite : IAsyncLifetime
{
    private readonly Process server = new();
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("Lab74Tests-");
    private Uri address = null!;

    public async Task InitializeAsync()
    {
        var start = new ProcessStartInfo("dotnet", "lab7.4.dll --urls http://127.0.0.1:0")
        {
            WorkingDirectory = AppContext.BaseDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.Environment["DOTNET_ENVIRONMENT"] = "Development";
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        start.Environment["SqliteDemo"] = "true";
        start.Environment["ConnectionStrings__DefaultConnection"] = "TestOnly";
        start.Environment["ConnectionStrings__Demo"] = $"Data Source={folder.FullName}/test.db";
        start.Environment["Logging__LogLevel__Microsoft.Hosting.Lifetime"] = "Information";
        start.Environment["Logging__LogLevel__Microsoft.EntityFrameworkCore"] = "Warning";
        server.StartInfo = start;
        var ready = new TaskCompletionSource<Uri>(TaskCreationOptions.RunContinuationsAsynchronously);
        var log = new StringBuilder();
        void ReadLine(object sender, DataReceivedEventArgs e)
        {
            if (e.Data == null) return;
            lock (log) log.AppendLine(e.Data);
            var match = Regex.Match(e.Data, @"Now listening on: (http://127\.0\.0\.1:\d+)");
            if (match.Success) ready.TrySetResult(new Uri(match.Groups[1].Value));
        }
        server.OutputDataReceived += ReadLine;
        server.ErrorDataReceived += ReadLine;
        server.EnableRaisingEvents = true;
        server.Exited += (_, _) => ready.TrySetException(new Exception("Сайт завершил работу."));
        server.Start();
        server.BeginOutputReadLine();
        server.BeginErrorReadLine();
        try
        {
            address = await ready.Task.WaitAsync(TimeSpan.FromSeconds(45));
        }
        catch (Exception ex)
        {
            if (server.HasExited) server.WaitForExit();
            throw new InvalidOperationException("Не удалось запустить тестовый сайт. " + log, ex);
        }
    }

    public HttpClient CreateClient() => new(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseProxy = false
    }) { BaseAddress = address };

    public async Task DisposeAsync()
    {
        if (!server.HasExited) server.Kill();
        await server.WaitForExitAsync();
        server.Dispose();
        folder.Delete(recursive: true);
    }
}
