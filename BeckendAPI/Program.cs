/* =========================================================================
 * MODULE   : Program.cs
 * DESKRIPSI: Entry point utama Web API (EF Core MySQL toko_grosir_db, JWT Auth & Controllers - snake_case).
 * ========================================================================= */
using System;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using BeckendAPI.Data;
using BeckendAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Configure Connection String & EF Core MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. Register JwtService & Auth Services
builder.Services.AddScoped<JwtService>();

// 3. Configure JWT Bearer Authentication
var secretKey = builder.Configuration["JwtSettings:SecretKey"] ?? "TokoGrosirSuperSecureSecretJwtKey2026!#MegaCrypticKeyForTokenSignature";
var issuer = builder.Configuration["JwtSettings:Issuer"] ?? "TokoGrosirWebApi";
var audience = builder.Configuration["JwtSettings:Audience"] ?? "TokoGrosirClients";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ValidateIssuer = true,
        ValidIssuer = issuer,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// 4. Configure Controllers with snake_case JSON Naming Policy
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

builder.Services.AddOpenApi();

// 5. Configure CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// Auto-Ensure DB Schema Creation & Migration (100% Matching Laravel snake_case)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    // Hapus indeks unik lama pada tabel MySQL jika masih terpasang, lalu ganti dengan indeks non-unik
    try { db.Database.ExecuteSqlRaw("ALTER TABLE item_unit_barcodes DROP INDEX IX_item_unit_barcodes_barcode;"); } catch { }
    try { db.Database.ExecuteSqlRaw("CREATE INDEX IX_item_unit_barcodes_barcode ON item_unit_barcodes(barcode);"); } catch { }
}

// Pipeline configurations
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Global Exception Handler / Logger
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
