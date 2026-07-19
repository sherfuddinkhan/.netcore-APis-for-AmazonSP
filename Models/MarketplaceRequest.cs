namespace AmazonSellerApi.Models
{
    public class MarketplaceRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string? Region { get; set; }
        public string? ServiceName { get; set; }
        public string? Environment { get; set; }
    }
}
