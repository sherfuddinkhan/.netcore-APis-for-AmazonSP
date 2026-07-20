namespace AmazonSellerApi.Models
{
    public class PricingRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string Region { get; set; } = "us-east-1";
        public string ServiceName { get; set; } = "execute-api";
        public string Environment { get; set; } = "sandbox";

        public string? Sku { get; set; }
        public string? Asin { get; set; }
        public string? MarketplaceId { get; set; }
        public string ItemCondition { get; set; } = "New";
        public string CustomerType { get; set; } = "Consumer";
    }
}
