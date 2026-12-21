namespace Domain
{
    public class DomainResult
    {
        public const string InvalidState= "InvalidState";
        public const string ValidationFailed = "ValidationFailed";
        public const string NotFound = "NotFound";
        public const string CatalogUnavailable = "CatalogUnavailable";
        public bool IsSuccess { get; }
        public string? ErrorCode { get; }
        public string? ErrorMessage { get; }

        protected DomainResult(bool state, string? errorCode, string? errorMessage)
        {
            this.IsSuccess = state;
            this.ErrorCode = errorCode;
            this.ErrorMessage = errorMessage;
        }

        public static DomainResult Success() => new(true, null, null);
        public static DomainResult Failure(string errorCode, string errorMessage) => new(false, errorCode, errorMessage);
    }
}
