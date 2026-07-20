namespace AmazonSellerApi.Models
{
    public class FeedsRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string Region { get; set; } = "us-east-1";
        public string ServiceName { get; set; } = "execute-api";
        public string Environment { get; set; } = "production";

        public string? ContentType { get; set; }
        public string? FeedType { get; set; }
        public List<string> MarketplaceIds { get; set; } = new();
        public string? InputFeedDocumentId { get; set; }
        public string? FeedId { get; set; }
    }
}
