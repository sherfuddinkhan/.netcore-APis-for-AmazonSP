namespace AmazonSellerApi.Models
{
    public class NotificationsRequest
    {
        public string? AccessToken { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string Region { get; set; } = "us-east-1";
        public string Environment { get; set; } = "production";

        public string? WebhookUrl { get; set; }
        public string? DestinationId { get; set; }
        public string? NotificationType { get; set; }
    }
}
