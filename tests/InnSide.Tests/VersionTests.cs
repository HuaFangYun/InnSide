using System.Net.Http.Json;
using InnSide.Contracts;
using InnSide.Tests.Infrastructure;

namespace InnSide.Tests;

public sealed class VersionTests(InnSideAppFactory factory)
{
    [Fact]
    public async Task Version_returns_the_commit_without_signing_in()
    {
        using var client = factory.CreateClient();

        var version = await client.GetFromJsonAsync<VersionDto>(ApiRoutes.Version, TestContext.Current.CancellationToken);

        // The SDK stamps the git commit into the build, so a build from a checkout has a full SHA.
        Assert.NotNull(version);
        Assert.Matches("^[0-9a-f]{40}$", version.Commit);
    }
}
