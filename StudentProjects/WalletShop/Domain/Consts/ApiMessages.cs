namespace Sep2026.WalletShop.Domain.Consts;

public static class ApiMessages
{
    public static class User
    {
        public const string EmailAlreadyExists = "Email already exists.";
    }

    public static class Wallet
    {
        public const string SavingSuccessful    = "Saving Successful.";
        public const string UpdatingSuccessful  = "Updating Successful.";
        public const string UpdatingFailed      = "Updating Failed.";
        public const string DeletingSuccessful  = "Deleting Successful.";
        public const string SellingSuccessful   = "Selling Successful.";
        public const string WalletNotFound      = "Wallet not found.";
        public const string InsufficientStock   = "Insufficient stock.";
        public const string StockDeductionFailed = "Stock deduction failed.";
    }
}
