using static Sep2026.WalletShop.Domain.Features.PointFeature.PointApiConstants.Messages;
using static Sep2026.WalletShop.Domain.Features.PointFeature.PointApiConstants;
using static Sep2026.WalletShop.Domain.Features.PointFeature.PointApiEndpointType;

namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public static class PointApiEndpointTypeExtensions
{
    #region GetRoute

    public static string GetRoute(this PointApiEndpointType endpointType) => endpointType switch
    {
        ProcessEvent    => Routes.ProcessEvent,
        GetBalance      => Routes.GetBalance,
        ActiveRewards   => Routes.ActiveRewards,
        ClaimRedemption => Routes.ClaimRedemption,
        _ => throw new ArgumentException(InvalidEndpoint, nameof(endpointType))
    };

    #endregion
}
