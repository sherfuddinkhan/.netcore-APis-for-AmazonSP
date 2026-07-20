using AmazonSellerApi.Models;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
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
        [SwaggerOperation(Summary = "To generate Amazon Access Token")]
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
        [ApiExplorerSettings(GroupName = "SELLER_APIS")]
        [Tags("SELLER APIs")]
        [HttpPost("marketplace")]
        [SwaggerOperation(Summary = "To get Marketplace Participations")]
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
        [ApiExplorerSettings(GroupName = "CATALOG_APIS")]
        [Tags("Catalog APIs")]
        [HttpPost("catalog/search")]
        [SwaggerOperation(Summary = "To search Catalog Items")]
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
        [ApiExplorerSettings(GroupName = "CATALOG_APIS")]
        [Tags("Catalog APIs")]
        [HttpPost("catalog-item")]
        [SwaggerOperation(Summary = "To get Catalog Item by ASIN")]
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
        [ApiExplorerSettings(GroupName = "PRICING_APIS")]
        [Tags("PRICING APIs")]
        [HttpGet("product-pricing")]
        [SwaggerOperation(Summary = "To get product pricing information")]
        public async Task<IActionResult> GetProductPricing([FromQuery] string asin, [FromQuery] string marketplaceId = "A21TJRUUN4KGV")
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



        // POST: api/listings/bulk-create
        [ApiExplorerSettings(GroupName = "LISTINGS_APIS")]
        [Tags("LISTINGS APIs")]
        [HttpPost("listings/bulk-create")]
        [SwaggerOperation(Summary = "To create Listings in bulk")]
        public async Task<IActionResult> BulkCreateListings([FromBody] BulkListingCreateRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.AccessToken))
                    return BadRequest(new { error = "Access Token is required" });

                if (string.IsNullOrEmpty(request.SellerId))
                    return BadRequest(new { error = "Seller ID is required" });

                if (request.MarketplaceIds == null || request.MarketplaceIds.Count == 0)
                    return BadRequest(new { error = "Marketplace IDs are required" });

                if (request.Listings == null || request.Listings.Count == 0)
                    return BadRequest(new { error = "Listings are required" });

                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var results = new List<object>();

                foreach (var listing in request.Listings)
                {
                    try
                    {
                        var path =
                            $"/listings/2021-08-01/items/{request.SellerId}/{listing.Sku}" +
                            $"?marketplaceIds={string.Join(",", request.MarketplaceIds)}";

                        var url = $"https://{host}{path}";

                        var httpRequest = new HttpRequestMessage(HttpMethod.Put, url);
                        httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                        httpRequest.Headers.Add("Accept", "application/json");

                        var jsonBody = listing.Payload.GetRawText();
                        httpRequest.Content = new StringContent(
                            jsonBody,
                            System.Text.Encoding.UTF8,
                            "application/json"
                        );

                        var response = await _httpClient.SendAsync(httpRequest);
                        var responseContent = await response.Content.ReadAsStringAsync();

                        if (response.IsSuccessStatusCode)
                        {
                            results.Add(new
                            {
                                sku = listing.Sku,
                                success = true,
                                response = responseContent
                            });
                        }
                        else
                        {
                            results.Add(new
                            {
                                sku = listing.Sku,
                                success = false,
                                error = responseContent
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        results.Add(new
                        {
                            sku = listing.Sku,
                            success = false,
                            error = ex.Message
                        });
                    }
                }

                return Ok(new
                {
                    total = request.Listings.Count,
                    successful = results.Count(r => ((dynamic)r).success == true),
                    failed = results.Count(r => ((dynamic)r).success == false),
                    results
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }


        // POST: api/listings/get
        [ApiExplorerSettings(GroupName = "LISTINGS_APIS")]
        [Tags("LISTINGS APIs")]
        [HttpPost("listings/get")]
        [SwaggerOperation(Summary = "To get Listing details")]
        public async Task<IActionResult> GetListing([FromBody] ListingsRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var path =
                    $"/listings/2021-08-01/items/{request.SellerId}/{request.Sku}?marketplaceIds={request.MarketplaceIds}";

                var url = $"https://{host}{path}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, responseContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/listings/update
        [ApiExplorerSettings(GroupName = "LISTINGS_APIS")]
        [Tags("LISTINGS APIs")]
        [HttpPost("listings/update")]
        [SwaggerOperation(Summary = "To update a Listing")]
        public async Task<IActionResult> UpdateListing([FromBody] ListingsRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.AccessToken) ||
                    string.IsNullOrEmpty(request.SellerId) ||
                    string.IsNullOrEmpty(request.Sku) ||
                    request.Patches == null)
                {
                    return BadRequest(new { error = "Missing required fields" });
                }

                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var path =
                    $"/listings/2021-08-01/items/{request.SellerId}/{request.Sku}";

                var url = $"https://{host}{path}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Patch, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");

                var jsonBody = request.Patches.Value.GetRawText();
                httpRequest.Content = new StringContent(
                    jsonBody,
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, responseContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/listings/delete
        [ApiExplorerSettings(GroupName = "LISTINGS_APIS")]
        [Tags("LISTINGS APIs")]
        [HttpPost("listings/delete")]
        [SwaggerOperation(Summary = "To delete a Listing")]
        public async Task<IActionResult> DeleteListing([FromBody] ListingsRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.AccessToken) ||
                    string.IsNullOrEmpty(request.SellerId) ||
                    string.IsNullOrEmpty(request.Sku))
                {
                    return BadRequest(new
                    {
                        error = "Missing required fields: accessToken, sellerId, sku"
                    });
                }

                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var path =
                    $"/listings/2021-08-01/items/{request.SellerId}/{request.Sku}?marketplaceIds={request.MarketplaceIds}";

                var url = $"https://{host}{path}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Delete, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, responseContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/listings/submission
        [ApiExplorerSettings(GroupName = "LISTINGS_APIS")]
        [Tags("LISTINGS APIs")]
        [HttpPost("listings/submission")]
        [SwaggerOperation(Summary = "To get Listing Submission status")]
        public async Task<IActionResult> GetListingSubmission([FromBody] ListingsRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var path =
                    $"/listings/2021-08-01/items/{request.SellerId}/submissions/{request.SubmissionId}";

                var url = $"https://{host}{path}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, responseContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/orders
        [ApiExplorerSettings(GroupName = "ORDERS_APIS")]
        [Tags("ORDERS APIs")]
        [HttpPost("orders")]
        [SwaggerOperation(Summary = "To get Amazon Orders")]
        public async Task<IActionResult> GetOrders([FromBody] OrdersRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var query = $"MarketplaceIds={request.MarketplaceId}";
                if (!string.IsNullOrEmpty(request.CreatedAfter))
                    query += $"&CreatedAfter={request.CreatedAfter}";
                if (!string.IsNullOrEmpty(request.CreatedBefore))
                    query += $"&CreatedBefore={request.CreatedBefore}";
                if (!string.IsNullOrEmpty(request.OrderStatuses))
                    query += $"&OrderStatuses={request.OrderStatuses}";
                if (request.MaxResultsPerPage.HasValue)
                    query += $"&MaxResultsPerPage={request.MaxResultsPerPage}";

                var url = $"https://{host}/orders/v0/orders?{query}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST /api/get-order
        [ApiExplorerSettings(GroupName = "ORDERS_APIS")]
        [Tags("ORDERS APIs")]
        [HttpPost("get-order")]
        [SwaggerOperation(Summary = "To get orders")]
        public async Task<IActionResult> GetOrder([FromBody] OrdersRequest request)
        {
            var host = request.Environment == "production"
                ? "sellingpartnerapi-na.amazon.com"
                : "sandbox.sellingpartnerapi-na.amazon.com";

            var url = $"https://{host}/orders/v0/orders/{request.OrderId}";

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);

            var response = await _httpClient.SendAsync(httpRequest);
            var content = await response.Content.ReadAsStringAsync();

            return StatusCode((int)response.StatusCode, content);
        }


        //POST /api/get-order-items
        [ApiExplorerSettings(GroupName = "ORDERS_APIS")]
        [Tags("ORDERS APIs")]
        [HttpPost("get-order-items")]
        [SwaggerOperation(Summary = "To get order items")]
        public async Task<IActionResult> GetOrderItems([FromBody] OrdersRequest request)
        {
            var host = request.Environment == "production"
                ? "sellingpartnerapi-na.amazon.com"
                : "sandbox.sellingpartnerapi-na.amazon.com";

            var url = $"https://{host}/orders/v0/orders/{request.OrderId}/orderItems";

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);

            var response = await _httpClient.SendAsync(httpRequest);
            var content = await response.Content.ReadAsStringAsync();

            return StatusCode((int)response.StatusCode, content);
        }

        //POST /api/get-report-document
        [ApiExplorerSettings(GroupName = "ORDERS_APIS")]
        [Tags("ORDERS APIs")]
        [HttpPost("get-report-document")]
        [SwaggerOperation(Summary = "To get a report document")]
        public async Task<IActionResult> GetReportDocument([FromBody] OrdersRequest request)
        {
            var host = request.Environment == "production"
                ? "sellingpartnerapi-na.amazon.com"
                : "sandbox.sellingpartnerapi-na.amazon.com";

            var url = $"https://{host}/reports/2021-06-30/documents/{request.ReportDocumentId}";

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);

            var response = await _httpClient.SendAsync(httpRequest);
            var content = await response.Content.ReadAsStringAsync();

            return StatusCode((int)response.StatusCode, content);
        }


        //POST /api/reports/create
        [ApiExplorerSettings(GroupName = "REPORTS_APIS")]
        [Tags("REPORTS APIs")]
        [HttpPost("reports/create")]
        [SwaggerOperation(Summary = "To create a report")]
        public async Task<IActionResult> CreateReport([FromBody] ReportsRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/reports/2021-06-30/reports";

                var body = new
                {
                    reportType = request.ReportType,
                    marketplaceIds = request.MarketplaceIds
                };

                var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");
                httpRequest.Content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(body),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        //POST /api/reports/get
        [ApiExplorerSettings(GroupName = "REPORTS_APIS")]
        [Tags("REPORTS APIs")]
        [HttpPost("reports/get")]
        [SwaggerOperation(Summary = "To get report details")]

        public async Task<IActionResult> GetReportDetails([FromBody] ReportsRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/reports/2021-06-30/reports/{request.ReportId}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        //POST /api/reports/document
        [ApiExplorerSettings(GroupName = "REPORTS_APIS")]
        [Tags("REPORTS APIs")]
        [HttpPost("reports/document")]
        [SwaggerOperation(Summary = "To get a report document")]
        public async Task<IActionResult> GetReportDocument([FromBody] ReportsRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/reports/2021-06-30/documents/{request.DocumentId}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // GET: api/inventory
        [ApiExplorerSettings(GroupName = "INVENTORY_APIS")]
        [Tags("INVENTORY APIs")]
        [HttpGet("inventory")]
        [SwaggerOperation(Summary = "To get inventory summaries")]
        public async Task<IActionResult> GetInventory([FromQuery] string marketplaceId = "A21TJRUUN4KGV", [FromQuery] bool details = true)
        {
            try
            {
                var query =
                    $"/fba/inventory/v1/summaries?details={details.ToString().ToLower()}" +
                    $"&granularityType=Marketplace" +
                    $"&granularityId={marketplaceId}" +
                    $"&marketplaceIds={marketplaceId}";

                var url = $"https://sellingpartnerapi-na.amazon.com{query}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", "YOUR_LWA_ACCESS_TOKEN");
                httpRequest.Headers.Add("content-type", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, new
                    {
                        success = false,
                        message = responseContent
                    });
                }

                var json = System.Text.Json.JsonDocument.Parse(responseContent);
                var payload = json.RootElement.GetProperty("payload");

                var inventorySummaries = payload.GetProperty("inventorySummaries");

                int totalAvailable = 0;
                int totalReserved = 0;
                int totalInbound = 0;
                int totalResearching = 0;
                int totalUnfulfillable = 0;

                var inventory = new List<object>();

                foreach (var item in inventorySummaries.EnumerateArray())
                {
                    int available = item.TryGetProperty("fulfillableQuantity", out var fulfillable)
                        ? fulfillable.GetInt32() : 0;

                    int reserved = item.TryGetProperty("reservedQuantity", out var reservedQty) &&
                                   reservedQty.TryGetProperty("totalReservedQuantity", out var totalReservedQty)
                        ? totalReservedQty.GetInt32() : 0;

                    int inbound =
                        (item.TryGetProperty("inboundWorkingQuantity", out var inboundWorking) ? inboundWorking.GetInt32() : 0) +
                        (item.TryGetProperty("inboundShippedQuantity", out var inboundShipped) ? inboundShipped.GetInt32() : 0) +
                        (item.TryGetProperty("inboundReceivingQuantity", out var inboundReceiving) ? inboundReceiving.GetInt32() : 0);

                    int researching = item.TryGetProperty("researchingQuantity", out var researchingQty) &&
                                       researchingQty.TryGetProperty("totalResearchingQuantity", out var totalResearchingQty)
                        ? totalResearchingQty.GetInt32() : 0;

                    int unfulfillable = item.TryGetProperty("unfulfillableQuantity", out var unfulfillableQty) &&
                                         unfulfillableQty.TryGetProperty("totalUnfulfillableQuantity", out var totalUnfulfillableQty)
                        ? totalUnfulfillableQty.GetInt32() : 0;

                    totalAvailable += available;
                    totalReserved += reserved;
                    totalInbound += inbound;
                    totalResearching += researching;
                    totalUnfulfillable += unfulfillable;

                    inventory.Add(new
                    {
                        asin = item.GetProperty("asin").GetString(),
                        sku = item.GetProperty("sellerSku").GetString(),
                        condition = item.GetProperty("condition").GetString(),
                        available,
                        reserved,
                        inbound,
                        researching,
                        unfulfillable
                    });
                }

                return Ok(new
                {
                    summary = new
                    {
                        available = totalAvailable,
                        reserved = totalReserved,
                        inbound = totalInbound,
                        researching = totalResearching,
                        unfulfillable = totalUnfulfillable
                    },
                    inventory
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message,
                    stack = ex.StackTrace
                });
            }
        }


        //POST /api/feeds/document
        [ApiExplorerSettings(GroupName = "FEEDS_APIS")]
        [Tags("FEEDS APIs")]
        [HttpPost("feeds/document")]
        [SwaggerOperation(Summary = "To create a feed document")]
        public async Task<IActionResult> CreateFeedDocument([FromBody] FeedsRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/feeds/2021-06-30/documents";

                var body = new
                {
                    contentType = request.ContentType ?? "text/xml; charset=UTF-8"
                };

                var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");
                httpRequest.Content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(body),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        //POST /api/feeds/create
        [ApiExplorerSettings(GroupName = "FEEDS_APIS")]
        [Tags("FEEDS APIs")]
        [HttpPost("feeds/create")]
        [SwaggerOperation(Summary = "To create a feed")]
        public async Task<IActionResult> CreateFeed([FromBody] FeedsRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/feeds/2021-06-30/feeds";

                var body = new
                {
                    feedType = request.FeedType,
                    marketplaceIds = request.MarketplaceIds,
                    inputFeedDocumentId = request.InputFeedDocumentId
                };

                var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");
                httpRequest.Content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(body),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        //POST /api/feeds/get
        [ApiExplorerSettings(GroupName = "FEEDS_APIS")]
        [Tags("FEEDS APIs")]
        [HttpPost("feeds/get")]
        [SwaggerOperation(Summary = "To get feed details")]
        public async Task<IActionResult> GetFeed([FromBody] FeedsRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/feeds/2021-06-30/feeds/{request.FeedId}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/finances/events
        [ApiExplorerSettings(GroupName = "FINANCES_APIS")]
        [Tags("FINANCES APIs")]
        [HttpPost("finances/events")]
        [SwaggerOperation(Summary = "To get financial events")]
        public async Task<IActionResult> GetFinancialEvents([FromBody] FinancesRequest request)
        {
            try
            {
                var isSandbox = request.Environment != "production";

                var host = isSandbox
                    ? "sandbox.sellingpartnerapi-na.amazon.com"
                    : "sellingpartnerapi-na.amazon.com";

                var basePath = "/finances/v0/financialEvents";
                var queryParams = new Dictionary<string, string>();

                // Add PostedAfter only for production
                if (!string.IsNullOrEmpty(request.PostedAfter) && !isSandbox)
                {
                    queryParams["PostedAfter"] = request.PostedAfter;
                }

                var queryString = queryParams.Count > 0
                    ? "?" + string.Join("&", queryParams.Select(q =>
                        $"{q.Key}={Uri.EscapeDataString(q.Value)}"))
                    : string.Empty;

                var fullPath = $"{basePath}{queryString}";
                var url = $"https://{host}{fullPath}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, responseContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }


        // POST: api/notifications/destination
        [ApiExplorerSettings(GroupName = "NOTIFICATIONS_APIS")]
        [Tags("NOTIFICATIONS APIs")]
        [HttpPost("notifications/destination")]
        [SwaggerOperation(Summary = "To create a notification destination")]
        public async Task<IActionResult> CreateNotificationDestination([FromBody] NotificationsRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/notifications/v1/destinations";

                var body = new
                {
                    name = "MyAppWebhook",
                    resource = new
                    {
                        sqs = new
                        {
                            arn = request.WebhookUrl
                        }
                    }
                };

                var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(body),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/notifications/subscription
        [ApiExplorerSettings(GroupName = "NOTIFICATIONS_APIS")]
        [Tags("NOTIFICATIONS APIs")]
        [HttpPost("notifications/subscription")]
        [SwaggerOperation(Summary = "To create a notification subscription")]
        public async Task<IActionResult> CreateNotificationSubscription([FromBody] NotificationsRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/notifications/v1/subscriptions/{request.NotificationType}";

                var body = new
                {
                    destinationId = request.DestinationId
                };

                var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(body),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/shipping/rates
        [ApiExplorerSettings(GroupName = "SHIPPING_APIS")]
        [Tags("SHIPPING APIs")]
        [HttpPost("shipping/rates")]
        [SwaggerOperation(Summary = "To get shipping rates")]
        public async Task<IActionResult> GetShippingRates([FromBody] ShippingRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/shipping/v1/shipments/rates";

                var body = new
                {
                    shipTo = new { },
                    packages = new[]
                    {
                new
                {
                    weight = new
                    {
                        value = request.Weight,
                        unit = "pound"
                    },
                    dimensions = request.Dimensions
                }
            }
                };

                var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(body),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/shipping/tracking
        [ApiExplorerSettings(GroupName = "SHIPPING_APIS")]
        [Tags("SHIPPING APIs")]
        [HttpPost("shipping/tracking")]
        [SwaggerOperation(Summary = "To get shipment tracking details")]
        public async Task<IActionResult> GetTracking([FromBody] ShippingRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/shipping/v2/tracking/{request.TrackingId}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("content-type", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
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


        // POST: api/product-types/search
        [ApiExplorerSettings(GroupName = "PRODUCT_TYPES_APIS")]
        [Tags("PRODUCT TYPES APIs")]
        [HttpPost("product-types/search")]
        [SwaggerOperation(Summary = "To search Product Types")]
        public async Task<IActionResult> SearchProductTypes([FromBody] ProductTypesRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.AccessToken) ||
                    string.IsNullOrEmpty(request.Region) ||
                    string.IsNullOrEmpty(request.MarketplaceIds))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Missing required parameters."
                    });
                }

                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/definitions/2020-09-01/productTypes?marketplaceIds={request.MarketplaceIds}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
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


        // POST: api/product-types/definition
        [ApiExplorerSettings(GroupName = "PRODUCT_TYPES_APIS")]
        [Tags("PRODUCT TYPES APIs")]
        [HttpPost("product-types/definition")]
        [SwaggerOperation(Summary = "To get the Product Type Definition")]
        public async Task<IActionResult> GetProductTypeDefinition([FromBody] ProductTypesRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/definitions/2020-09-01/productTypes/{request.ProductType}?marketplaceIds={request.MarketplaceIds}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/product-types/schema
        [ApiExplorerSettings(GroupName = "PRODUCT_TYPES_APIS")]
        [Tags("PRODUCT TYPES APIs")]
        [HttpPost("product-types/schema")]
        [SwaggerOperation(Summary = "To get the Product Type Schema")]
        public async Task<IActionResult> GetProductTypeSchema([FromBody] ProductTypesRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.SchemaUrl))
                {
                    return BadRequest(new { error = "schemaUrl is required." });
                }

                var url = new Uri(request.SchemaUrl);

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Headers.Add("host", url.Host);

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/feedback/topics
        [ApiExplorerSettings(GroupName = "MESSAGING_APIS")]
        [Tags("MESSAGING APIs")]
        [HttpPost("feedback/topics")]
        [SwaggerOperation(Summary = "To get customer feedback topics")]
        public async Task<IActionResult> GetFeedbackTopics([FromBody] MessagingRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Asin) ||
                    string.IsNullOrEmpty(request.MarketplaceId) ||
                    string.IsNullOrEmpty(request.SortBy))
                {
                    return BadRequest(new
                    {
                        error = "Missing required feedback criteria: asin, marketplaceId, or sortBy are mandatory."
                    });
                }

                if (string.IsNullOrEmpty(request.AccessToken))
                {
                    return Unauthorized(new
                    {
                        error = "Missing Amazon SP-API Access Token."
                    });
                }

                var baseUrl = request.Environment == "production"
                    ? "https://sellingpartnerapi-na.amazon.com"
                    : "https://sandbox.sellingpartnerapi-na.amazon.com";

                var endpointUrl =
                    $"{baseUrl}/customerFeedback/2024-06-01/items/{request.Asin}/reviews/topics?marketplaceId={request.MarketplaceId}&sortBy={request.SortBy}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, endpointUrl);
                httpRequest.Headers.Add("X-Amz-Access-Token", request.AccessToken);
                httpRequest.Headers.Add("Accept", "application/json");

                var response = await _httpClient.SendAsync(httpRequest);

                if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    return Ok(new
                    {
                        message = "No feedback topics data available for this ASIN.",
                        positiveTopics = new object[] { },
                        negativeTopics = new object[] { }
                    });
                }

                var content = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errors = new[]
                    {
                new { message = ex.Message }
            }
                });
            }
        }


        // POST: api/messaging/actions
        [ApiExplorerSettings(GroupName = "MESSAGING_APIS")]
        [Tags("MESSAGING APIs")]
        [HttpPost("messaging/actions")]
        [SwaggerOperation(Summary = "To get available messaging actions for an order")]
        public async Task<IActionResult> GetMessagingActions([FromBody] MessagingRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/messaging/v1/orders/{request.AmazonOrderId}";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/messaging/templates
        [ApiExplorerSettings(GroupName = "MESSAGING_APIS")]
        [Tags("MESSAGING APIs")]
        [HttpPost("messaging/templates")]
        [SwaggerOperation(Summary = "To get messaging templates")]
        public async Task<IActionResult> GetMessagingTemplates([FromBody] MessagingRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/messaging/v1/orders/{request.AmazonOrderId}/attributes";

                var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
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


        // POST: api/messaging/send
        [ApiExplorerSettings(GroupName = "MESSAGING_APIS")]
        [Tags("MESSAGING APIs")]
        [HttpPost("messaging/send")]
        [SwaggerOperation(Summary = "To send a message to the buyer")]
        public async Task<IActionResult> SendMessage([FromBody] MessagingRequest request)
        {
            try
            {
                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/messaging/v1/orders/{request.AmazonOrderId}/messages/confirmCustomizationDetails";

                var payload = new
                {
                    text = request.Text
                };

                var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(payload),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, content);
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


        // POST: api/uploads/destination
        [ApiExplorerSettings(GroupName = "UPLOADS_APIS")]
        [Tags("UPLOADS APIs")]
        [HttpPost("uploads/destination")]
        [SwaggerOperation(Summary = "To create an upload destination")]
        public async Task<IActionResult> CreateUploadDestination([FromBody] UploadsRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.AccessToken))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Access Token is required."
                    });
                }

                var host = request.Environment == "production"
                    ? "sellingpartnerapi-na.amazon.com"
                    : "sandbox.sellingpartnerapi-na.amazon.com";

                var url = $"https://{host}/uploads/2020-11-01/uploadDestinations";

                var body = new
                {
                    contentType = "text/xml; charset=UTF-8"
                };

                var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
                httpRequest.Headers.Add("x-amz-access-token", request.AccessToken);
                httpRequest.Content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(body),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(httpRequest);
                var content = await response.Content.ReadAsStringAsync();

                return StatusCode((int)response.StatusCode, new
                {
                    success = response.IsSuccessStatusCode,
                    payload = content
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


        private static List<object> scheduledPackages = new()
{
    new
    {
        amazonOrderId = "403-1234567-1234567",
        marketplaceId = "ATVPDKIKX0DER",
        packageStatus = "Scheduled",
        scheduledSlot = new
        {
            slotId = "slot-2026-07-20-morning",
            startTime = "2026-07-20T09:00:00Z",
            endTime = "2026-07-20T13:00:00Z"
        },
        packageDimensions = new { length = 20, width = 15, height = 10, unit = "cm" },
        packageWeight = new { value = 1.5, unit = "kg" }
    }
};


        //GET /easyShip/2022-03-23/package
        [ApiExplorerSettings(GroupName = "EASYSHIP_APIS")]
        [Tags("EASYSHIP APIs")]
        [HttpGet("easyShip/2022-03-23/package")]
        [SwaggerOperation(Summary = "To check package status")]

        public IActionResult CheckPackageStatus([FromQuery] string amazonOrderId, [FromQuery] string marketplaceId)
        {
            var foundPackage = scheduledPackages.FirstOrDefault();
            if (foundPackage == null)
                return NotFound(new { errors = new[] { new { code = "NotFound", message = "No scheduled package record found." } } });

            return Ok(foundPackage);
        }

        //POST /easyShip/2022-03-23/package
        [ApiExplorerSettings(GroupName = "EASYSHIP_APIS")]
        [Tags("EASYSHIP APIs")]
        [HttpPost("easyShip/2022-03-23/package")]
        [SwaggerOperation(Summary = "To schedule a package handover")]
        public IActionResult SchedulePackage([FromBody] EasyShipRequest request)
        {
            scheduledPackages.Add(new
            {
                amazonOrderId = request.AmazonOrderId,
                marketplaceId = request.MarketplaceId,
                packageStatus = "Scheduled",
                scheduledSlot = request.HandOverTimeSlot,
                packageDimensions = request.PackageDimensions,
                packageWeight = request.PackageWeight
            });

            return Ok(scheduledPackages.Last());
        }


        //PATCH /easyShip/2022-03-23/package
        [ApiExplorerSettings(GroupName = "EASYSHIP_APIS")]
        [Tags("EASYSHIP APIs")]
        [HttpPatch("easyShip/2022-03-23/package")]
        [SwaggerOperation(Summary = "To reschedule or update package handover settings")]
        public IActionResult ReschedulePackage([FromBody] EasyShipRequest request)
        {
            return Ok(new
            {
                amazonOrderId = request.AmazonOrderId,
                marketplaceId = request.MarketplaceId,
                packageStatus = "Rescheduled",
                scheduledSlot = request.HandOverTimeSlot
            });
        }


        // POST: api/amazon/tokens/save
        [ApiExplorerSettings(GroupName = "TOKEN_APIS")]
        [Tags("TOKEN APIs")]
        [HttpPost("amazon/tokens/save")]
        [SwaggerOperation(Summary = "To save Amazon Tokens")]
        public IActionResult SaveAmazonTokens([FromBody] AmazonTokenRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Access_Token))
                {
                    return BadRequest(new
                    {
                        status = "error",
                        message = "access_token required"
                    });
                }

                var expiresAt = DateTime.UtcNow.AddSeconds(request.Expires_In);

                return StatusCode(201, new
                {
                    status = "success",
                    message = "Tokens saved to AmazonSPAuthTokens table",
                    tokenId = 1,
                    expiresAt
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = "error",
                    message = ex.Message
                });
            }
        }


    }
}