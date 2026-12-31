var builder = DistributedApplication.CreateBuilder(args);

var repoRoot = Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "..", ".."));

builder.AddExecutable(
        "docs",
        "dotnet",
        repoRoot,
        "nwui-dev",
        "--project", "samples/MaterialExpressive.Docs/MaterialExpressive.Docs.csproj",
        "--port", "8765")
    .WithHttpEndpoint(port: 8765, name: "http", isProxied: false)
    .WithExternalHttpEndpoints();

builder.Build().Run();
