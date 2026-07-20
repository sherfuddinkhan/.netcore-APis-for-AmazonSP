using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Annotations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();

// Configure Swagger/OpenAPI
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
// Default Access Token APIs
c.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "AccessToken APIs",
    Version = "v1"
});

    // All API groups
    c.SwaggerDoc("SELLER_APIS", new OpenApiInfo { Title = "SELLER APIs", Version = "v1" });
    c.SwaggerDoc("CATALOG_APIS", new OpenApiInfo { Title = "Catalog APIs", Version = "v1" });
    c.SwaggerDoc("LISTINGS_APIS", new OpenApiInfo { Title = "LISTINGS APIs", Version = "v1" });
    c.SwaggerDoc("ORDERS_APIS", new OpenApiInfo { Title = "ORDERS APIs", Version = "v1" });
    c.SwaggerDoc("REPORTS_APIS", new OpenApiInfo { Title = "REPORTS APIs", Version = "v1" });
    c.SwaggerDoc("PRICING_APIS", new OpenApiInfo { Title = "PRICING APIs", Version = "v1" });
    c.SwaggerDoc("INVENTORY_APIS", new OpenApiInfo { Title = "INVENTORY APIs", Version = "v1" });
    c.SwaggerDoc("FEEDS_APIS", new OpenApiInfo { Title = "FEEDS APIs", Version = "v1" });
    c.SwaggerDoc("FINANCES_APIS", new OpenApiInfo { Title = "FINANCES APIs", Version = "v1" });
    c.SwaggerDoc("NOTIFICATIONS_APIS", new OpenApiInfo { Title = "NOTIFICATIONS APIs", Version = "v1" });
    c.SwaggerDoc("SHIPPING_APIS", new OpenApiInfo { Title = "SHIPPING APIs", Version = "v1" });
    c.SwaggerDoc("PRODUCT_TYPES_APIS", new OpenApiInfo { Title = "PRODUCT TYPES APIs", Version = "v1" });
    c.SwaggerDoc("MESSAGING_APIS", new OpenApiInfo { Title = "MESSAGING APIs", Version = "v1" });
    c.SwaggerDoc("UPLOADS_APIS", new OpenApiInfo { Title = "UPLOADS APIs", Version = "v1" });
    c.SwaggerDoc("EASYSHIP_APIS", new OpenApiInfo { Title = "EASYSHIP APIs", Version = "v1" });
    c.SwaggerDoc("TOKEN_APIS", new OpenApiInfo { Title = "TOKEN APIs", Version = "v1" });

    // Include APIs in their matching Swagger document
    c.DocInclusionPredicate((docName, apiDesc) =>
    {
        // APIs without GroupName go to v1
        if (string.IsNullOrEmpty(apiDesc.GroupName))
        {
            return docName == "v1";
        }

        // APIs with GroupName go to their matching Swagger document
        return apiDesc.GroupName.Equals(docName, StringComparison.OrdinalIgnoreCase);
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AccessToken APIs");
    c.SwaggerEndpoint("/swagger/SELLER_APIS/swagger.json", "SELLER APIs");
    c.SwaggerEndpoint("/swagger/CATALOG_APIS/swagger.json", "Catalog APIs");
    c.SwaggerEndpoint("/swagger/LISTINGS_APIS/swagger.json", "LISTINGS APIs");
    c.SwaggerEndpoint("/swagger/ORDERS_APIS/swagger.json", "ORDERS APIs");
    c.SwaggerEndpoint("/swagger/REPORTS_APIS/swagger.json", "REPORTS APIs");
    c.SwaggerEndpoint("/swagger/PRICING_APIS/swagger.json", "PRICING APIs");
    c.SwaggerEndpoint("/swagger/INVENTORY_APIS/swagger.json", "INVENTORY APIs");
    c.SwaggerEndpoint("/swagger/FEEDS_APIS/swagger.json", "FEEDS APIs");
    c.SwaggerEndpoint("/swagger/FINANCES_APIS/swagger.json", "FINANCES APIs");
    c.SwaggerEndpoint("/swagger/NOTIFICATIONS_APIS/swagger.json", "NOTIFICATIONS APIs");
    c.SwaggerEndpoint("/swagger/SHIPPING_APIS/swagger.json", "SHIPPING APIs");
    c.SwaggerEndpoint("/swagger/PRODUCT_TYPES_APIS/swagger.json", "PRODUCT TYPES APIs");
    c.SwaggerEndpoint("/swagger/MESSAGING_APIS/swagger.json", "MESSAGING APIs");
    c.SwaggerEndpoint("/swagger/UPLOADS_APIS/swagger.json", "UPLOADS APIs");
    c.SwaggerEndpoint("/swagger/EASYSHIP_APIS/swagger.json", "EASYSHIP APIs");
    c.SwaggerEndpoint("/swagger/TOKEN_APIS/swagger.json", "TOKEN APIs");
});
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
