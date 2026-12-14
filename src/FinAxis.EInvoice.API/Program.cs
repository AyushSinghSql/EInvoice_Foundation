using FinAxis.EInvoice.API.Infrastructure;
using FinAxis.EInvoice.Domain.Entities;
using FinAxis.EInvoice.API.Repositories;
using FinAxis.EInvoice.API.Service;
using FinAxis.EInvoice.Infrastructure.AspProviders;
using FinAxis.EInvoice.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IClaimsTenantContext, ClaimsTenantContext>();

var connectionString = builder.Configuration.GetConnectionString("EInvoiceDb")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

builder.Services.AddDbContext<EInvoiceDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["Authentication:Authority"];
    options.Audience = builder.Configuration["Authentication:Audience"];
    options.RequireHttpsMetadata = true;
});
builder.Services.AddAuthorization();

builder.Services.AddDbContext<EInvoiceDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("EInvoiceDb"),
        npgsql => npgsql.EnableRetryOnFailure(5)));
builder.Services.AddScoped<IAspProviderFactory, AspProviderFactory>();
builder.Services.AddScoped<IEInvoiceAspProvider, PlaceholderAspProvider>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<JwtTokenService>();


var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    try { await next(); }
    catch (UnauthorizedAccessException ex)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.Run();
