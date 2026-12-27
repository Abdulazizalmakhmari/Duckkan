using System.Security.Claims;
using System.Text;
using Application.Dukkan;
using Application.Dukkan.Common;
using Infastructure.Dukkan;
using Infastructure.Dukkan.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddApplication();

builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString(
        "DefaultConnection")!);

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// JWT Configuration
var jwt = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "JWT settings are missing.");

if (Encoding.UTF8.GetByteCount(jwt.Key) < 32 ||
    string.IsNullOrWhiteSpace(jwt.Issuer) ||
    string.IsNullOrWhiteSpace(jwt.Audience) ||
    jwt.ExpiryMinutes <= 0)
{
    throw new InvalidOperationException(
        "Invalid JWT settings.");
}

builder.Services.AddSingleton(jwt);

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,

                ValidateAudience = true,
                ValidAudience = jwt.Audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.Key)),

                ValidAlgorithms =
                    new[] { SecurityAlgorithms.HmacSha256 },

                RoleClaimType = ClaimTypes.Role,

                NameClaimType = ClaimTypes.NameIdentifier,

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

await AdminSeeder.SeedAsync(
    app.Services,
    app.Environment.IsDevelopment()
        ? builder.Configuration["Admin:Email"]
        : null,
    app.Environment.IsDevelopment()
        ? builder.Configuration["Admin:Password"]
        : null);

app.UseHttpsRedirection();

app.UseRouting();

// Enable CORS
app.UseCors("AngularPolicy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/test", () => "Dukkan API is running");

app.Run();