using System.Text;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Sep2026.WalletShop.Domain.Models.PointApi;
using static Sep2026.WalletShop.Domain.Features.PointFeature.PointApiEndpointType;
using static Sep2026.WalletShop.Domain.Features.PointFeature.PointApiConstants.Messages;
using static System.Net.Mime.MediaTypeNames;

namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public class PointApiService : IPointApiService
{
    private readonly HttpClient _client;
    private readonly IOptionsMonitor<PointApiSettings> _settings;

    public PointApiService(IHttpClientFactory httpClientFactory, IOptionsMonitor<PointApiSettings> settings)
    {
        _client   = httpClientFactory.CreateClient(PointApiConstants.ClientName);
        _settings = settings;
    }

    #region Factories

    private static readonly Dictionary<PointApiEndpointType, Func<string, object?, HttpRequestMessage>> Factories = new()
    {
        [ProcessEvent] = (route, req) => new HttpRequestMessage(HttpMethod.Post, route)
        {
            Content = new StringContent(JsonConvert.SerializeObject(req), Encoding.UTF8, Application.Json)
        },

        [GetBalance] = (route, req) => new HttpRequestMessage(
            HttpMethod.Get,
            $"{route}/{(req as AccountBalanceRequest)?.ExternalUserId}"),

        [ActiveRewards] = (route, _) =>
            new HttpRequestMessage(HttpMethod.Get, route),

        [ClaimRedemption] = (route, req) => new HttpRequestMessage(HttpMethod.Post, route)
        {
            Content = new StringContent(JsonConvert.SerializeObject(req), Encoding.UTF8, Application.Json)
        },
    };

    #endregion

    #region ExecuteAsync

    public async Task<Result<TResponse>> ExecuteAsync<TRequest, TResponse>(
        PointApiEndpointType endpointType,
        TRequest request)
        where TRequest : class
        where TResponse : class
    {
        if (!_settings.CurrentValue.Enabled)
            return Result<TResponse>.Disabled();

        try
        {
            var route = endpointType.GetRoute();

            if (!Factories.TryGetValue(endpointType, out var factory))
                throw new ArgumentException(InvalidEndpoint, nameof(endpointType));

            using var httpRequestMessage = factory(route, request);

            if (request is null && httpRequestMessage.Method == HttpMethod.Post)
                return Result<TResponse>.Failure($"{RequestBodyRequired}: {route}");

            using var response = await _client.SendAsync(httpRequestMessage);
            return await ParseJsonResponseAsync<TResponse>(response);
        }
        catch (Exception ex)
        {
            return Result<TResponse>.Failure(ex.Message);
        }
    }

    #endregion

    #region ParseJsonResponseAsync

    private static async Task<Result<TResponse>> ParseJsonResponseAsync<TResponse>(HttpResponseMessage response)
        where TResponse : class
    {
        if (!response.IsSuccessStatusCode)
            return Result<TResponse>.Failure(await GetErrorMessageAsync(response));

        var body = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(body))
            return Result<TResponse>.Failure(EmptyResponse);

        var data = JsonConvert.DeserializeObject<TResponse>(body);
        return data is null
            ? Result<TResponse>.Failure(EmptyResponse)
            : Result<TResponse>.Ok(data);
    }

    #endregion

    #region GetErrorMessageAsync

    private static async Task<string> GetErrorMessageAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        return string.IsNullOrWhiteSpace(body)
            ? $"HTTP {(int)response.StatusCode}"
            : $"{body}";
    }

    #endregion
}
