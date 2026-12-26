using CollectionPlatform.Api.Features.Authentication.GoogleLogin;
using CollectionPlatform.Api.Shared.Auth;
using CollectionPlatform.Api.Shared.Auth.Email;
using CollectionPlatform.Api.Shared.Auth.Jwt;
using CollectionPlatform.Api.Shared.Database;
using CollectionPlatform.Api.Shared.Discovery;
using CollectionPlatform.Api.Shared.Hosting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
var isOpenApiGeneration = Assembly.GetEntryAssembly()?.GetName().Name == "GetDocument.Insider";

if (!isOpenApiGeneration)
{
    builder
        .AddDatabase()
        .AddIdentity()
        .AddJwt()
        .AddGoogle()
        .AddEmail();
}
else
{
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer();
}

builder.AddApiHost();

var app = builder.Build();

if (!isOpenApiGeneration && app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<CollectionPlatformDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.UseExceptionHandler()
    .UseHttpsRedirection()
    .UseCors()
    .UseAuthentication()
    .UseAuthorization();

app.MapDiscoveredEndpoints();

app.Run();

public partial class Program;
