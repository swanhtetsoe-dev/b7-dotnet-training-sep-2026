namespace Sep2026.WalletShop.Domain.Features.PointFeature;

public static class PointApiConstants
{
    #region Consts

    public const string ClientName    = "PointApi";
    public const string ConfigSection = "PointApi";

    #endregion

    public static class Routes
    {
        public const string ProcessEvent      = "/api/v1/events/process";
        public const string GetBalance       = "/api/v1/accounts/lookup";
        public const string ActiveRewards    = "/api/v1/rewards/active";
        public const string ClaimRedemption  = "/api/v1/redemption/claim";
    }

    public static class Messages
    {
        public const string PointSystemDisabled = "Point system disabled.";
        public const string RewardClaimed       = "Reward Claimed.";
        public const string DailyRewardClaimed  = "Daily reward claimed.";
        public const string UserNotFound        = "User not found.";
        public const string EmptyResponse       = "Empty response";
        public const string RequestBodyRequired = "A request body is required for this endpoint";
        public const string InvalidEndpoint     = "Invalid point API endpoint";
    }
}
