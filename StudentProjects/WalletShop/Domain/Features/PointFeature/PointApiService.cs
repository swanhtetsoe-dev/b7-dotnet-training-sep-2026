using System.Text;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Sep2026.WalletShop.Domain.Models.PointApi;
using static Sep2026.WalletShop.Domain.Features.PointFeature.PointApiEndpointType;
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

            return endpointType switch
            {
                ProcessEvent => await PostJsonAsync<TResponse>(
                    route,
                    request as AwardPointsRequest),

                GetBalance => await GetAsync<TResponse>(
                    $"{route}/{(request as AccountBalanceRequest)?.ExternalUserId}"),

                ActiveRewards => await GetAsync<TResponse>(route),

                ClaimRedemption => await PostJsonAsync<TResponse>(
                    route,
                    request as ClaimRewardRequest),

                _ => throw new ArgumentException(PointApiConstants.Messages.InvalidEndpoint, nameof(endpointType))
            };
        }
        catch (Exception ex)
        {
            return Result<TResponse>.Failure(ex.Message);
        }
    }

    #endregion

    #region GetAsync

    private async Task<Result<TResponse>> GetAsync<TResponse>(string url)
        where TResponse : class
    {
        using var response = await _client.GetAsync(url);
        return await ParseJsonResponseAsync<TResponse>(response);
    }

    #endregion

    #region PostJsonAsync

    private async Task<Result<TResponse>> PostJsonAsync<TResponse>(string url, object? body)
        where TResponse : class
    {
        if (body is null)
            return Result<TResponse>.Failure($"{PointApiConstants.Messages.RequestBodyRequired}: {url}");

        var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, Application.Json);
      
        using var response = await _client.PostAsync(url, content);    
        return await ParseJsonResponseAsync<TResponse>(response);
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
            return Result<TResponse>.Failure(PointApiConstants.Messages.EmptyResponse);

        var data = JsonConvert.DeserializeObject<TResponse>(body);
        return data is null
            ? Result<TResponse>.Failure(PointApiConstants.Messages.EmptyResponse)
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
