using TrainingAMedic.Exam.Api.Data;
using TrainingAMedic.Exam.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Database ──────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Application Services ──────────────────────────────────
// JwtAuthService reads real claims from AUTH-002 Bearer tokens.
// Falls back to FallbackTrainingCenterId until AUTH-002 adds that claim.
builder.Services.AddScoped<IAuthService, JwtAuthService>();

// ── JWT Authentication middleware ─────────────────────────
// We don't validate the signature here — AUTH-002 backend issues and validates
// tokens. We only read claims from the token to identify the caller.
// When AUTH-002 shares their JWT secret/public key, add full validation here.
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer           = false,
            ValidateAudience         = false,
            ValidateLifetime         = false,   // set to true in production
            ValidateIssuerSigningKey = false,   // set to true + add key in production
            SignatureValidator       = (token, _) =>
            {
                var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                return handler.ReadToken(token);
            }
        };
    });
builder.Services.AddAuthorization();

// ── HTTP Client (for calling AUTH-003 Users API) ──────────
builder.Services.AddHttpClient("AuthApi");

// ── Controllers ───────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));

// ── Swagger / OpenAPI ─────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Training a Medic — Exam API", Version = "v1" });
});

// ── CORS — allow both React dev servers ──────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

var app = builder.Build();

// ── Auto-apply migrations + seed on startup (dev only) ────
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

// ── Middleware Pipeline ───────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Training a Medic — Exam API v1");
    c.RoutePrefix = "swagger";
});

app.UseCors("DevCors");
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();

