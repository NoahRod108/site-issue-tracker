using Microsoft.EntityFrameworkCore;
using SiteIssueTracker.Api.Data;
using Microsoft.AspNetCore.Authorization;
using SiteIssueTracker.Api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container - DI.
builder.Services.AddDbContext<AppDbContext>((services, options) =>
    options.UseSqlServer(
        services.GetRequiredService<IConfiguration>().GetConnectionString("IssueTracker")
        ?? throw new InvalidOperationException("Connection string 'IssueTracker' is not configured.")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.CanEdit, policy => policy.RequireRole(Roles.Contributor))
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Site Issue Tracker v1"));

    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;