namespace AmazonSellerApi.Models
{
    public class CatalogSearchRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string Region { get; set; } = "us-east-1";
        public string ServiceName { get; set; } = "execute-api";
        public string Environment { get; set; } = "production";

        public List<string> MarketplaceIds { get; set; } = new();
        public List<string> Keywords { get; set; } = new();
        public List<string> Identifiers { get; set; } = new();
        public string? IdentifiersType { get; set; }
        public List<string> IncludedData { get; set; } = new();

        public string Locale { get; set; } = "en_US";
        public int PageSize { get; set; } = 20;
        public string? PageToken { get; set; }
    }
}
