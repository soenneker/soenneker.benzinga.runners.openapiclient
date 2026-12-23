using Soenneker.Tests.HostedUnit;

namespace Soenneker.Benzinga.Runners.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class BenzingaOpenApiClientRunnerTests : HostedUnitTest
{
    public BenzingaOpenApiClientRunnerTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }
}
