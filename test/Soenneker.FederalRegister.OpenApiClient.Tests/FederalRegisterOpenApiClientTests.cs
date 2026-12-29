using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.FederalRegister.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FederalRegisterOpenApiClientTests : HostedUnitTest
{
    public FederalRegisterOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task BuildsProviderRequest()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new FederalRegisterOpenApiClient(adapter);
        var request = client.Documents.ByDocumentNumberJson["2026-12345"].ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://www.federalregister.gov/api/v1/documents/2026-12345.json");
    }

    [Test]
    public async Task KeepsExtensionAndEncodesSearchParameters()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new FederalRegisterOpenApiClient(adapter);
        var csv = client.Documents.ByDocumentNumberCsv["2026-12345"].ToGetRequestInformation();
        await Assert.That(csv.URI.AbsolutePath).IsEqualTo("/api/v1/documents/2026-12345.csv");
        var search = client.DocumentsJson.ToGetRequestInformation(q => q.QueryParameters.Conditionsterm = "test");
        await Assert.That(System.Uri.UnescapeDataString(search.URI.Query)).Contains("conditions[term]=test");
    }
}
