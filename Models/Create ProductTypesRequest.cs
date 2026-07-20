namespace AmazonSellerApi.Models
{
    public class ProductTypesRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string Region { get; set; } = "us-east-1";
        public string ServiceName { get; set; } = "execute-api";
        public string Environment { get; set; } = "production";

        public string? MarketplaceIds { get; set; }
        public string? ProductType { get; set; }
        public string? SchemaUrl { get; set; }
    }
}
