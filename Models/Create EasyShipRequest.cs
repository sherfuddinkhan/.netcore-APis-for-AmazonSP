namespace AmazonSellerApi.Models
{
    public class EasyShipRequest
    {
        public string? AccessToken { get; set; }
        public string? AmazonOrderId { get; set; }
        public string? MarketplaceId { get; set; }
        public PackageDimensions? PackageDimensions { get; set; }
        public PackageWeight? PackageWeight { get; set; }
        public HandOverTimeSlot? HandOverTimeSlot { get; set; }
    }

    public class PackageDimensions
    {
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string Unit { get; set; } = "cm";
    }

    public class PackageWeight
    {
        public decimal Value { get; set; }
        public string Unit { get; set; } = "kg";
    }

    public class HandOverTimeSlot
    {
        public string? SlotId { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
    }
}
