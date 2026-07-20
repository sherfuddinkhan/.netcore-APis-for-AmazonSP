using System.Text.Json;

namespace AmazonSellerApi.Models
{
    public class BulkListingCreateRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string? Region { get; set; }
        public string? ServiceName { get; set; }
        public string? Environment { get; set; }

        public string? SellerId { get; set; }
        public List<string> MarketplaceIds { get; set; } = new();
        public List<ListingItem> Listings { get; set; } = new();
    }

    public class ListingItem
    {
        public string? Sku { get; set; }
        public JsonElement Payload { get; set; }
    }
}
