namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public static class PointApiEndpointTypeExtensions
{
    #region GetRoute

    public static string GetRoute(this PointApiEndpointType endpointType) => endpointType switch
    {
        PointApiEndpointType.ProcessEvent    => PointApiConstants.Routes.ProcessEvent,
        PointApiEndpointType.GetBalance      => PointApiConstants.Routes.GetBalance,
        PointApiEndpointType.ActiveRewards    => PointApiConstants.Routes.ActiveRewards,
        PointApiEndpointType.ClaimRedemption => PointApiConstants.Routes.ClaimRedemption,
        _ => throw new ArgumentException(PointApiConstants.Messages.InvalidEndpoint, nameof(endpointType))
    };

    #endregion
}
