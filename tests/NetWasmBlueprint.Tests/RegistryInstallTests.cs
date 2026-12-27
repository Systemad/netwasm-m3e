using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class RegistryInstallTests
{
    [Test]
    public async Task RegistryBuildInstallRewriteDiffPreserveAndRemoveWorkEndToEnd()
    {
        var repoRoot = ManifestTests.FindRepoRoot();
        var sandbox = Path.Combine(repoRoot, "artifacts", "test-registry-consumer-" + Guid.NewGuid().ToString("N")[..8]);
        var registryOut = Path.Combine(sandbox, "registry");
        var consumerDir = Path.Combine(sandbox, "ConsumerApp");
        Directory.CreateDirectory(consumerDir);

        try
        {
            string[] expectedEntries =
            [
                "appbar",
                "aspectratio",
                "banner",
                "bottomnav",
                "bpavatar",
                "bpprogress",
                "bpspinner",
                "bptoggle",
                "buttongroup",
                "chip",
                "descriptionlist",
                "highlighter",
                "image",
                "item",
                "marker",
                "navtabs",
                "notificationbadge",
                "rating",
                "scrollarea",
                "sectionheader",
                "segmentedcontrol",
                "slider",
                "stat",
                "stepper",
                "textlink",
                "timeinput",
                "timeline",
                "typography",
            ];

            // 1. Build the registry using the official NwUi.Cli tool.
            var build = await RunDotnetAsync(repoRoot, "nwui", "registry", "build", "src/Components", registryOut);
            await Assert.That(build.ExitCode).IsEqualTo(0);
            await Assert.That(File.Exists(Path.Combine(registryOut, "index.json"))).IsTrue();
            foreach (var entry in expectedEntries)
            {
                await Assert.That(File.Exists(Path.Combine(registryOut, entry + ".json"))).IsTrue();
            }

            // 2. Serve the built registry over localhost HTTP (officially supported for local testing).
            await using var server = StaticHttpServer.Start(registryOut);

            // 3. Create a clean consumer project and initialize NetWasm.UI.Kit.
            var csprojPath = Path.Combine(consumerDir, "ConsumerApp.csproj");
            await File.WriteAllTextAsync(csprojPath, """
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <TargetFramework>netstandard2.1</TargetFramework>
                    <RootNamespace>ConsumerApp</RootNamespace>
                    <Nullable>enable</Nullable>
                    <LangVersion>latest</LangVersion>
                  </PropertyGroup>
                  <ItemGroup>
                    <PackageReference Include="NwUi" Version="0.23.0" />
                  </ItemGroup>
                </Project>
                """);

            var init = await RunDotnetAsync(repoRoot, "nwui", "init", "--project", csprojPath);
            await Assert.That(init.ExitCode).IsEqualTo(0);

            // 4. Register our external registry, list it, and install all Batch 1 entries alongside official @nwui/button.
            var regAdd = await RunDotnetAsync(repoRoot, "nwui", "registry", "add", "blueprint", server.BaseUrl, "--project", csprojPath);
            await Assert.That(regAdd.ExitCode).IsEqualTo(0);

            var list = await RunDotnetAsync(repoRoot, "nwui", "list", "@blueprint", "--project", csprojPath);
            await Assert.That(list.ExitCode).IsEqualTo(0);
            foreach (var entry in expectedEntries)
            {
                await Assert.That(list.Output).Contains(entry);
            }

            var addKit = await RunDotnetAsync(repoRoot, "nwui", "add", "button", "avatar", "progress", "table", "--project", csprojPath);
            await Assert.That(addKit.ExitCode).IsEqualTo(0);

            var addArgs = new List<string> { "nwui", "add" };
            addArgs.AddRange(expectedEntries.Select(e => "@blueprint/" + e));
            addArgs.AddRange(["--project", csprojPath]);
            var addAll = await RunDotnetAsync(repoRoot, [.. addArgs]);
            await Assert.That(addAll.ExitCode).IsEqualTo(0);

            // 5. Verify installed files and namespace rewrite from NetWasmBlueprint -> ConsumerApp.Components.UI.Blueprint.
            var installedRoot = Path.Combine(consumerDir, "Components", "UI", "@blueprint");
            var avatarNwui = Path.Combine(installedRoot, "BpAvatar", "BpAvatar.nwui");
            var avatarImageCs = Path.Combine(installedRoot, "BpAvatar", "BpAvatarImage.cs");
            var progressNwui = Path.Combine(installedRoot, "BpProgress", "BpProgress.nwui");
            var textLinkNwui = Path.Combine(installedRoot, "TextLink", "TextLink.nwui");
            await Assert.That(File.Exists(avatarNwui)).IsTrue();
            await Assert.That(File.Exists(avatarImageCs)).IsTrue();
            await Assert.That(File.Exists(progressNwui)).IsTrue();
            await Assert.That(File.Exists(textLinkNwui)).IsTrue();
            await Assert.That(await File.ReadAllTextAsync(avatarNwui)).Contains("@namespace ConsumerApp.Components.UI.Blueprint");
            await Assert.That(await File.ReadAllTextAsync(avatarImageCs)).Contains("namespace ConsumerApp.Components.UI.Blueprint;");
            await Assert.That(await File.ReadAllTextAsync(progressNwui)).Contains("@namespace ConsumerApp.Components.UI.Blueprint");
            await Assert.That(await File.ReadAllTextAsync(textLinkNwui)).Contains("@namespace ConsumerApp.Components.UI.Blueprint");

            // 6. Verify the fresh consumer compiles cleanly with official Kit 0.3.0 components and all @blueprint components without name conflicts.
            var compile = await RunDotnetAsync(repoRoot, "build", csprojPath, "-c", "Release");
            await Assert.That(compile.ExitCode).IsEqualTo(0);

            // 7. Verify diff is clean, local edits are preserved on re-add, and remove works.
            var diffClean = await RunDotnetAsync(repoRoot, "nwui", "diff", "--project", csprojPath);
            await Assert.That(diffClean.ExitCode).IsEqualTo(0);

            const string customMarker = "// local consumer customization";
            await File.AppendAllTextAsync(avatarImageCs, Environment.NewLine + customMarker + Environment.NewLine);

            var diffEdited = await RunDotnetAsync(repoRoot, "nwui", "diff", "--project", csprojPath);
            await Assert.That(diffEdited.Output).Contains("BpAvatarImage.cs");

            var reAdd = await RunDotnetAsync(repoRoot, "nwui", "add", "@blueprint/bpavatar", "--project", csprojPath);
            await Assert.That(reAdd.Output).Contains("kept");
            await Assert.That(await File.ReadAllTextAsync(avatarImageCs)).Contains(customMarker);

            var remove = await RunDotnetAsync(repoRoot, "nwui", "remove", "@blueprint/bpavatar", "--force", "--project", csprojPath);
            await Assert.That(remove.ExitCode).IsEqualTo(0);
            await Assert.That(File.Exists(avatarImageCs)).IsFalse();
        }
        finally
        {
            if (Directory.Exists(sandbox))
            {
                Directory.Delete(sandbox, recursive: true);
            }
        }
    }

    private static async Task<(int ExitCode, string Output)> RunDotnetAsync(string workingDir, params string[] args)
    {
        var psi = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = workingDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var arg in args)
        {
            psi.ArgumentList.Add(arg);
        }

        using var process = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start dotnet");
        var stdout = await process.StandardOutput.ReadToEndAsync();
        var stderr = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        return (process.ExitCode, stdout + Environment.NewLine + stderr);
    }

    private sealed class StaticHttpServer : IAsyncDisposable
    {
        private readonly HttpListener listener;
        private readonly CancellationTokenSource cts = new();
        private readonly Task loopTask;

        public string BaseUrl { get; }

        private StaticHttpServer(HttpListener listener, string baseUrl, string rootDir)
        {
            this.listener = listener;
            BaseUrl = baseUrl;
            loopTask = Task.Run(() => ServeAsync(rootDir, cts.Token));
        }

        public static StaticHttpServer Start(string rootDir)
        {
            int port;
            using (var tcp = new TcpListener(IPAddress.Loopback, 0))
            {
                tcp.Start();
                port = ((IPEndPoint)tcp.LocalEndpoint).Port;
            }

            var baseUrl = $"http://localhost:{port}";
            var listener = new HttpListener();
            listener.Prefixes.Add(baseUrl + "/");
            listener.Start();
            return new StaticHttpServer(listener, baseUrl, rootDir);
        }

        private async Task ServeAsync(string rootDir, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                HttpListenerContext ctx;
                try
                {
                    ctx = await listener.GetContextAsync();
                }
                catch
                {
                    break;
                }

                var relPath = (ctx.Request.Url?.AbsolutePath ?? "/").TrimStart('/');
                var filePath = Path.Combine(rootDir, relPath.Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(filePath))
                {
                    var bytes = await File.ReadAllBytesAsync(filePath, ct);
                    ctx.Response.ContentType = "application/json; charset=utf-8";
                    ctx.Response.ContentLength64 = bytes.Length;
                    await ctx.Response.OutputStream.WriteAsync(bytes, ct);
                }
                else
                {
                    ctx.Response.StatusCode = 404;
                    var msg = Encoding.UTF8.GetBytes("Not found");
                    await ctx.Response.OutputStream.WriteAsync(msg, ct);
                }

                ctx.Response.Close();
            }
        }

        public async ValueTask DisposeAsync()
        {
            cts.Cancel();
            listener.Stop();
            listener.Close();
            try { await loopTask; } catch { }
            cts.Dispose();
        }
    }
}
