namespace AmazonSellerApi.Models
{
    public class ShippingRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string Region { get; set; } = "us-east-1";
        public string Environment { get; set; } = "production";

        public string? OrderId { get; set; }
        public decimal Weight { get; set; }
        public Dimensions? Dimensions { get; set; }

        public string? TrackingId { get; set; }
    }

    public class Dimensions
    {
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string Unit { get; set; } = "inch";
    }
}