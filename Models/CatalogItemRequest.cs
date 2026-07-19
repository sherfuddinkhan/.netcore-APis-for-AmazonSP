namespace AmazonSellerApi.Models
{
    public class CatalogItemRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string Region { get; set; } = "us-east-1";
        public string ServiceName { get; set; } = "execute-api";
        public string Environment { get; set; } = "production";

        public string? Asin { get; set; }
        public List<string> MarketplaceIds { get; set; } = new();
        public List<string> IncludedData { get; set; } = new();
        public string Locale { get; set; } = "en_US";
    }
}