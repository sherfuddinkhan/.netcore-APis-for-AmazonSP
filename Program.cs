using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddHttpClient();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // AccessToken APIs section
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AccessToken APIs",
        Version = "v1"
    });

    // SELLER APIs section
    c.SwaggerDoc("SELLER APIs", new OpenApiInfo
    {
        Title = "SELLER APIs",
        Version = "v1"
    });
    c.SwaggerDoc("Catalog APIs", new OpenApiInfo
    {
        Title = "Catalog APIs",
        Version = "v1"
    });
    c.SwaggerDoc("PRICING APIs", new OpenApiInfo
    {
        Title = "PRICING APIs",
        Version = "v1"
    });
    // Decide which API goes into which Swagger section
    c.DocInclusionPredicate((docName, apiDesc) =>
    {
        if (docName == "SELLER APIs")
            return apiDesc.GroupName == "SELLER APIs";

        if (docName == "Catalog APIs")
            return apiDesc.GroupName == "Catalog APIs";

        if (docName == "LISTINGS APIs")
            return apiDesc.GroupName == "LISTINGS APIs";

        if (docName == "PRICING APIs")
            return apiDesc.GroupName == "PRICING APIs";

        return apiDesc.GroupName == null;
    });

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AccessToken APIs");
        c.SwaggerEndpoint("/swagger/SELLER APIs/swagger.json", "SELLER APIs");
        c.SwaggerEndpoint("/swagger/Catalog APIs/swagger.json", "Catalog APIs");
        c.SwaggerEndpoint("/swagger/PRICING APIs/swagger.json", "PRICING APIs");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
