using Sep2026.WalletShop.Domain.Models.PointApi;

namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public interface IPointApiService
{
    Task<Result<TResponse>> ExecuteAsync<TRequest, TResponse>(
        PointApiEndpointType endpointType,
        TRequest request)
        where TRequest : class
        where TResponse : class;
}
