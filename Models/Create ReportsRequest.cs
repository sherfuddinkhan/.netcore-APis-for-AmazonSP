namespace AmazonSellerApi.Models
{
    public class ReportsRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string Region { get; set; } = "us-east-1";
        public string ServiceName { get; set; } = "execute-api";
        public string Environment { get; set; } = "production";

        public string? ReportType { get; set; }
        public List<string> MarketplaceIds { get; set; } = new();

        public string? ReportId { get; set; }
        public string? DocumentId { get; set; }
    }
}
