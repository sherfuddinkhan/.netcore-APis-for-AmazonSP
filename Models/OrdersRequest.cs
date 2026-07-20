namespace AmazonSellerApi.Models
{
    public class OrdersRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string? Region { get; set; } = "us-east-1";
        public string? ServiceName { get; set; } = "execute-api";
        public string? Environment { get; set; } = "production";

        public string? MarketplaceId { get; set; }
        public string? CreatedAfter { get; set; }
        public string? CreatedBefore { get; set; }
        public string? OrderStatuses { get; set; }
        public int? MaxResultsPerPage { get; set; }

        public string? OrderId { get; set; }
        public string? ReportId { get; set; }
        public string? ReportDocumentId { get; set; }
    }
}
