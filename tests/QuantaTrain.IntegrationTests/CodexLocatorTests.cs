using QuantaTrain.Infrastructure;

namespace QuantaTrain.IntegrationTests;

public sealed class CodexLocatorTests
{
    [Fact]
    public void StandaloneCandidatesPreferNewestRelease()
    {
        var root = Path.Combine(Path.GetTempPath(), $"quantatrain-{Guid.NewGuid():N}");
        try
        {
            Directory.CreateDirectory(
                Path.Combine(
                    root,
                    ".codex",
                    "packages",
                    "standalone",
                    "releases",
                    "0.99.0-x86_64-pc-windows-msvc"));
            Directory.CreateDirectory(
                Path.Combine(
                    root,
                    ".codex",
                    "packages",
                    "standalone",
                    "releases",
                    "0.145.0-x86_64-pc-windows-msvc"));

            var candidates = CodexLocator.GetStandaloneCandidates(root);

            Assert.Equal(2, candidates.Count);
            Assert.Contains("0.145.0-", candidates[0]);
            Assert.Contains("0.99.0-", candidates[1]);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void DesktopCandidatesOnlyIncludeOfficialPackagesNewestFirst()
    {
        var root = Path.Combine(Path.GetTempPath(), $"quantatrain-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        try
        {
            foreach (var package in new[]
            {
                "OpenAI.Codex_26.2.0.0_x64__2p2nqsd0c76g0",
                "OpenAI.Codex_26.10.0.0_x64__2p2nqsd0c76g0",
                "OpenAI.Codex_99.0.0.0_x64__untrusted",
                "OpenAI.Codex_bad_x64__2p2nqsd0c76g0",
                "OpenAI.Codex_99.0.0.0_x86__2p2nqsd0c76g0",
                "OpenAI.CodexPrimaryRuntime_99.0.0.0_x64__2p2nqsd0c76g0",
            })
            {
                Directory.CreateDirectory(Path.Combine(root, package));
            }

            var candidates = CodexLocator.GetDesktopCandidates(root);

            Assert.Equal(2, candidates.Count);
            Assert.Equal(Path.Combine(root, "OpenAI.Codex_26.10.0.0_x64__2p2nqsd0c76g0",
                "app", "resources", "codex.exe"), candidates[0]);
            Assert.Contains("26.2.0.0", candidates[1]);
            Assert.Empty(CodexLocator.GetDesktopCandidates(Path.Combine(root, "absent")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }


    [Fact]
    public async Task UnlaunchableCandidateDoesNotAbortDiscovery()
    {
        var root = Path.Combine(Path.GetTempPath(), $"quantatrain-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        var candidate = Path.Combine(root, "codex.exe");
        try
        {
            await File.WriteAllTextAsync(candidate, "not an executable");

            var version = await CodexLocator.ProbeVersionAsync(
                candidate,
                CancellationToken.None);

            Assert.Null(version);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
