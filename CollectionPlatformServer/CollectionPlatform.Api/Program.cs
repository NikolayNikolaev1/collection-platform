using CollectionPlatform.Api.Shared.Auth;
using CollectionPlatform.Api.Shared.Database;
using CollectionPlatform.Api.Shared.Discovery;
using CollectionPlatform.Api.Shared.Domain.Entities;
using CollectionPlatform.Api.Shared.Exceptions;
using CollectionPlatform.Api.Shared.OpenApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var isOpenApiGeneration = Assembly.GetEntryAssembly()?.GetName().Name == "GetDocument.Insider";

if (!isOpenApiGeneration)
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString)) throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not set.");

    builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
    builder.Services.PostConfigure<JwtOptions>(options =>
    {
        var configuredKey = builder.Configuration["Jwt:Key"];
        if (!string.IsNullOrWhiteSpace(configuredKey)) options.Key = configuredKey;

        if (string.IsNullOrWhiteSpace(options.Issuer)) options.Issuer = "CollectionPlatform";
        if (string.IsNullOrWhiteSpace(options.Audience)) options.Audience = "CollectionPlatform.Api";
    });

    var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
    jwtOptions.Key = builder.Configuration["Jwt:Key"] ?? jwtOptions.Key;
    if (string.IsNullOrWhiteSpace(jwtOptions.Key)) throw new InvalidOperationException("Jwt:Key is not set.");
    if (string.IsNullOrWhiteSpace(jwtOptions.Issuer)) jwtOptions.Issuer = "CollectionPlatform";
    if (string.IsNullOrWhiteSpace(jwtOptions.Audience)) jwtOptions.Audience = "CollectionPlatform.Api";

    builder.Services.AddDbContext<CollectionPlatformDbContext>(options =>
        options.UseSqlServer(connectionString));

    builder.Services
        .AddIdentityCore<User>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
            options.Password.RequiredLength = 8;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        })
        .AddEntityFrameworkStores<CollectionPlatformDbContext>()
        .AddDefaultTokenProviders()
        .AddSignInManager();

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
                ClockSkew = TimeSpan.FromSeconds(30)
            };
        });
}
else
{
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer();
}

builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    options.AddOperationTransformer<BearerSecurityRequirementTransformer>();
});
builder.Services.AddDiscoveredServices();

var app = builder.Build();

if (!isOpenApiGeneration && app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<CollectionPlatformDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapDiscoveredEndpoints();

app.Run();

public partial class Program;
