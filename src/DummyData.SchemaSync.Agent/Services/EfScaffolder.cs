using System.Diagnostics;

namespace DummyData.SchemaSync.Agent.Services;

public sealed class EfScaffolder
{
    public async Task<(bool Success, string StdOut, string StdErr)> ScaffoldAsync(
        string root,
        string connectionString,
        string outputRoot,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(outputRoot);

        var entitiesDir = Path.Combine(outputRoot, "Entities");
        var contextDir = Path.Combine(outputRoot, "DbContext");
        Directory.CreateDirectory(entitiesDir);
        Directory.CreateDirectory(contextDir);

        var projectPath = Path.Combine(root, "DummyData.csproj");

        var psi = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        psi.ArgumentList.Add("ef");
        psi.ArgumentList.Add("dbcontext");
        psi.ArgumentList.Add("scaffold");
        psi.ArgumentList.Add(connectionString);
        psi.ArgumentList.Add("Microsoft.EntityFrameworkCore.SqlServer");
        psi.ArgumentList.Add("--context");
        psi.ArgumentList.Add("AppDbContext");
        psi.ArgumentList.Add("--output-dir");
        psi.ArgumentList.Add(entitiesDir);
        psi.ArgumentList.Add("--context-dir");
        psi.ArgumentList.Add(contextDir);
        psi.ArgumentList.Add("--force");
        psi.ArgumentList.Add("--no-onconfiguring");
        psi.ArgumentList.Add("--project");
        psi.ArgumentList.Add(projectPath);
        psi.ArgumentList.Add("--startup-project");
        psi.ArgumentList.Add(projectPath);

        using var process = Process.Start(psi) ?? throw new InvalidOperationException("Could not start dotnet ef process.");
        var stdout = await process.StandardOutput.ReadToEndAsync(cancellationToken);
        var stderr = await process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);

        return (process.ExitCode == 0, stdout, stderr);
    }
}
