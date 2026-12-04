using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using PropertyManagerFL.Application.ViewModels.MailMerge;
using PropertyManagerFL.UI.ApiWrappers;
using PropertyManagerFL.UI.Services.ClientApi;

namespace PropertyManagerFL.Tests;

/// <summary>
/// A failed mail merge used to return the API error body as if it were the generated document
/// path, so the caller marked the contract as issued with an invalid document. The wrapper must
/// only return a path for a successful response.
/// </summary>
public class MailMergeWrapperTests
{
    [Fact]
    public async Task NonSuccessStatus_ReturnsEmptyDocumentPath()
    {
        var wrapper = CreateWrapper(() => new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("Algo de errado ocorreu. Contacte o Administrador")
        });

        var result = await wrapper.MailMergeLetter(NewModel());

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public async Task Success_ReturnsTrimmedUnquotedPath()
    {
        var wrapper = CreateWrapper(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("\"C:\\\\Docs\\\\ContratoArrendamento_10.docx\"")
        });

        var result = await wrapper.MailMergeLetter(NewModel());

        Assert.Equal(@"C:\Docs\ContratoArrendamento_10.docx", result);
    }

    [Fact]
    public async Task SuccessWithEmptyBody_ReturnsEmptyDocumentPath()
    {
        var wrapper = CreateWrapper(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(string.Empty)
        });

        var result = await wrapper.MailMergeLetter(NewModel());

        Assert.Equal(string.Empty, result);
    }

    private static MailMergeModel NewModel() => new()
    {
        CodContrato = 10,
        WordDocument = "ContratoArrendamento.dotx"
    };

    private static WrapperMailMerge CreateWrapper(Func<HttpResponseMessage> responseFactory)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["BaseUrl"] = "https://localhost:5001/api",
                ["ApiKey"] = "test-api-key"
            })
            .Build();

        var httpClient = new HttpClient(new StubHandler(responseFactory));
        var clientConfiguration = new HttpClientConfigurationService(configuration);

        return new WrapperMailMerge(
            configuration,
            NullLogger<WrapperMailMerge>.Instance,
            httpClient,
            clientConfiguration);
    }

    private sealed class StubHandler(Func<HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
            => Task.FromResult(responseFactory());
    }
}
