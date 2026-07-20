using System.Text.Json;

namespace AmazonSellerApi.Models
{
    public class ListingsRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string? Region { get; set; } = "us-east-1";
        public string? ServiceName { get; set; } = "execute-api";
        public string? Environment { get; set; } = "production";

        public string? SellerId { get; set; }
        public string? Sku { get; set; }
        public string? MarketplaceIds { get; set; }

        public JsonElement? Patches { get; set; }

        public string? SubmissionId { get; set; }
    }
}
