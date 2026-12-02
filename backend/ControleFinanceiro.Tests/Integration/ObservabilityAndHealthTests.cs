using System.Net;
using System.Text;
using System.Text.Json;

namespace ControleFinanceiro.Tests.Integration;

public class ObservabilityAndHealthTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ObservabilityAndHealthTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_BancoConectado_Retorna200EStatusHealthy()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        var root = json.RootElement;

        Assert.Equal("Healthy", root.GetProperty("status").GetString());
        Assert.Equal("ControleFinanceiro.Api", root.GetProperty("service").GetString());
        Assert.True(root.GetProperty("checks").GetArrayLength() >= 1);
    }

    [Fact]
    public async Task HealthLive_AplicacaoAtiva_Retorna200EStatusHealthy()
    {
        var response = await _client.GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        Assert.Equal("Healthy", json.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Requisicao_SemCorrelationId_RetornaHeadersDeSegurancaECorrelationId()
    {
        var response = await _client.GetAsync("/health/live");

        Assert.True(response.Headers.TryGetValues("X-Correlation-Id", out var correlationValues));
        Assert.False(string.IsNullOrWhiteSpace(correlationValues?.FirstOrDefault()));

        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").FirstOrDefault());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").FirstOrDefault());
        Assert.Equal("no-referrer", response.Headers.GetValues("Referrer-Policy").FirstOrDefault());
    }

    [Fact]
    public async Task Requisicao_ComCorrelationId_PreservaMesmoCorrelationIdNaResposta()
    {
        const string expectedId = "devops-trace-12345";
        var request = new HttpRequestMessage(HttpMethod.Get, "/health/live");
        request.Headers.Add("X-Correlation-Id", expectedId);

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expectedId, response.Headers.GetValues("X-Correlation-Id").FirstOrDefault());
    }

    [Fact]
    public async Task RotaProtegida_SemTokenJwt_Retorna401Unauthorized()
    {
        var response = await _client.GetAsync("/api/gastos");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task RotaInexistente_Retorna404ComProblemDetails()
    {
        var response = await _client.GetAsync("/api/rota-que-nao-existe");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var mediaType = response.Content.Headers.ContentType?.MediaType;
        Assert.True(
            mediaType is "application/problem+json" or "application/json",
            $"Content-Type inesperado: {mediaType}");

        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        Assert.Equal(404, json.RootElement.GetProperty("status").GetInt32());
        Assert.True(json.RootElement.TryGetProperty("correlationId", out _));
    }

    [Theory]
    [InlineData("http://localhost:3000")]
    [InlineData("http://127.0.0.1:3000")]
    [InlineData("http://10.62.206.36:3000")]
    [InlineData("http://localhost:5500")]
    [InlineData("http://127.0.0.1:5500")]
    public async Task PreflightCors_OrigemPermitida_RetornaHeaderAccessControlAllowOrigin(string origin)
    {
        var request = new HttpRequestMessage(HttpMethod.Options, "/api/auth/register");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "content-type");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(origin, response.Headers.GetValues("Access-Control-Allow-Origin").FirstOrDefault());
    }

    [Fact]
    public async Task PostAuthRegister_ErroDeValidacaoComOriginLocalhost3000_PreservaHeaderCors()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/register")
        {
            Content = new StringContent(
                "{\"email\":\"email-invalido\",\"senha\":\"123\"}",
                Encoding.UTF8,
                "application/json")
        };
        request.Headers.Add("Origin", "http://localhost:3000");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("http://localhost:3000", response.Headers.GetValues("Access-Control-Allow-Origin").FirstOrDefault());
    }
}
