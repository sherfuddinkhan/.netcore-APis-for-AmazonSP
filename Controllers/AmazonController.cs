using AmazonSellerApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using Amazon.Runtime;
using Amazon.Runtime.Internal.Auth;
using System.Net.Http.Headers;
using AmazonSellerApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace AmazonSellerApi.Controllers
{
    [ApiController]
    [Route("api")]
    public class AccessTokenController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public AccessTokenController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // POST: api/token
        [HttpPost("token")]
        public async Task<IActionResult> GenerateToken([FromBody] TokenRequest request)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(request.ClientId) ||
                    string.IsNullOrEmpty(request.ClientSecret) ||
                    string.IsNullOrEmpty(request.RefreshToken))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Client ID, Client Secret and Refresh Token are required."
                    });
                }

                // Prepare form data
                var formData = new Dictionary<string, string>
                {
                    { "grant_type", "refresh_token" },
                    { "client_id", request.ClientId },
                    { "client_secret", request.ClientSecret },
                    { "refresh_token", request.RefreshToken }
                };

                var content = new FormUrlEncodedContent(formData);

                // Call Amazon API
                var response = await _httpClient.PostAsync(
                    "https://api.amazon.com/auth/o2/token",
                    content
                );

                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, responseContent);
                }
                // Parse the JSON response from Amazon
                var json = JsonDocument.Parse(responseContent);
                var accessToken = json.RootElement.GetProperty("access_token").GetString();
                // Return only AccessToken
                return Ok(new
                {
                    AccessToken = accessToken
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // POST: api/marketplace
        [ApiExplorerSettings(GroupName = "SELLER APIs")]
        [Tags("SELLER APIs")]
        [HttpPost("marketplace")]

        public async Task<IActionResult> GetMarketplaceParticipations([FromBody] MarketplaceRequest request)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(request.AccessToken) ||
                    string.IsNullOrEmpty(request.Region))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "AccessToken and Region are required."
                    });
                }

                // Select host based on environment
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/sellers/v1/marketplaceParticipations";

                // Create HTTP request
                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json")
                );
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);

                // Send request directly
                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, new
                    {
                        success = false,
                        amazonError = responseContent
                    });
                }

                return Ok(responseContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // POST: api/catalog/search
        [ApiExplorerSettings(GroupName = "Catalog APIs")]
        [Tags("Catalog APIs")]
        [HttpPost("catalog/search")]
        public async Task<IActionResult> SearchCatalogItems([FromBody] CatalogSearchRequest request)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(request.AccessToken))
                {
                    return BadRequest(new { error = "Access Token is required" });
                }

                if (string.IsNullOrEmpty(request.AwsAccessKey) ||
                    string.IsNullOrEmpty(request.AwsSecretKey))
                {
                    return BadRequest(new { error = "AWS Credentials are required" });
                }

                if (request.MarketplaceIds == null || request.MarketplaceIds.Count == 0)
                {
                    return BadRequest(new { error = "Marketplace ID is required" });
                }

                // Select host based on environment
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                // Build query parameters
                var queryParams = new List<string>
        {
            $"marketplaceIds={string.Join(",", request.MarketplaceIds)}"
        };

                if (request.Keywords?.Count > 0)
                    queryParams.Add($"keywords={string.Join(",", request.Keywords)}");

                if (request.Identifiers?.Count > 0)
                {
                    queryParams.Add($"identifiers={string.Join(",", request.Identifiers)}");
                    queryParams.Add($"identifiersType={request.IdentifiersType}");
                }

                if (request.IncludedData?.Count > 0)
                    queryParams.Add($"includedData={string.Join(",", request.IncludedData)}");

                if (!string.IsNullOrEmpty(request.Locale))
                    queryParams.Add($"locale={request.Locale}");

                queryParams.Add($"pageSize={request.PageSize}");

                if (!string.IsNullOrEmpty(request.PageToken))
                    queryParams.Add($"pageToken={request.PageToken}");

                var path = $"/catalog/2022-04-01/items?{string.Join("&", queryParams)}";
                var url = $"https://{host}{path}";

                // Create HTTP request
                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("accept", "application/json");
                httpRequest.Headers.Add("user-agent", "AmazonSellerAnalytics/1.0");

                // Send request
                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(response.StatusCode.GetHashCode(), new
                    {
                        success = false,
                        error = responseContent
                    });
                }

                return Ok(responseContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }
        // POST: api/catalog-item
        [ApiExplorerSettings(GroupName = "Catalog APIs")]
        [Tags("Catalog APIs")]
        [HttpPost("catalog-item")]
        public async Task<IActionResult> GetCatalogItem([FromBody] CatalogItemRequest request)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(request.AccessToken))
                {
                    return BadRequest(new { error = "Access Token is required" });
                }

                if (string.IsNullOrEmpty(request.AwsAccessKey) ||
                    string.IsNullOrEmpty(request.AwsSecretKey))
                {
                    return BadRequest(new { error = "AWS Credentials are required" });
                }

                if (string.IsNullOrEmpty(request.Asin))
                {
                    return BadRequest(new { error = "ASIN is required" });
                }

                if (request.MarketplaceIds == null || request.MarketplaceIds.Count == 0)
                {
                    return BadRequest(new { error = "Marketplace ID is required" });
                }

                // Select host based on environment
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                // Build path
                var path = $"/catalog/2022-04-01/items/{Uri.EscapeDataString(request.Asin)}";

                // Build query parameters
                var queryParams = new List<string>
        {
            $"marketplaceIds={string.Join(",", request.MarketplaceIds)}"
        };

                if (request.IncludedData?.Count > 0)
                {
                    queryParams.Add($"includedData={string.Join(",", request.IncludedData)}");
                }

                if (!string.IsNullOrEmpty(request.Locale))
                {
                    queryParams.Add($"locale={request.Locale}");
                }

                path += $"?{string.Join("&", queryParams)}";

                var url = $"https://{host}{path}";

                // Create HTTP request
                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("accept", "application/json");
                httpRequest.Headers.Add("user-agent", "AmazonSellerAnalytics/1.0");

                // Send request
                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, new
                    {
                        success = false,
                        error = responseContent
                    });
                }

                return Ok(responseContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }
        // GET: api/product-pricing
        [ApiExplorerSettings(GroupName = "PRICING APIs")]
        [Tags("PRICING APIs")]
        [HttpGet("product-pricing")]
        public async Task<IActionResult> GetProductPricing(
            [FromQuery] string asin,
            [FromQuery] string marketplaceId = "A21TJRUUN4KGV")
        {
            try
            {
                if (string.IsNullOrEmpty(asin))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "ASIN is required."
                    });
                }

                var path =
                    $"/products/pricing/v0/price?MarketplaceId={marketplaceId}&ItemType=Asin&Asins={asin}";

                var url = $"https://sellingpartnerapi-na.amazon.com{path}";

                // Create HTTP request
                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", "YOUR_LWA_ACCESS_TOKEN");
                httpRequest.Headers.Add("content-type", "application/json");

                // Send request
                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, new
                    {
                        success = false,
                        error = responseContent
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Product Pricing Retrieved Successfully",
                    data = responseContent
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }
    }
}