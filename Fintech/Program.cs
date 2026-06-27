using Fintech.Application.Auth;
using Fintech.Application.InterfaceService;
using Fintech.Application.Service;
using Fintech.Hnadler.fintechHnadler;
using Fintech.Infrastructure.Data;
using Fintech.Infrastructure.Identity;
using Fintech.Infrastructure.Injection;
using Fintech.Infrastructure.Messaging.Consumer;
using Fintech.Infrastructure.Security;
using Fintech.SerializeDate;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using RabbitMQ.Client;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers().AddJsonOptions(options => 
{
    options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
});
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Components ??= new();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Insira o token JWT"
            }
        };
        return Task.CompletedTask;
    });
});

// JWT
var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>()
        ?? throw new InvalidOperationException("JWT settings are not configured properly.");
builder.Services.AddSingleton(jwtSettings);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
    };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithMethods("GET", "POST", "PUT", "DELETE")
              .AllowAnyOrigin()
              .AllowAnyHeader();
    });
});

builder.Services.AddDbContext<FintechDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("FintechConnection")));

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ICryptoWalletService, CryptoWalletService>();
builder.Services.AddScoped<IPixKeyService, PixKeyService>();
builder.Services.AddScoped<ICryptoTransactionService, CryptoTransactionService>();
builder.Services.AddScoped<ITokenService, TokenService>();


builder.Services.AddScoped<IPasswordService, PasswordService>();

builder.Services.AddScoped<IPasswordHasher<ApplicationUser>,
    Argon2IdPasswordHasher<ApplicationUser>>();

//Handler
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<FintechExceptionHandler>();

//BackgroundSrvice
builder.Services.AddHostedService<PaymentProcessedConsumer>();
builder.Services.AddHostedService<PaymentFailedConsumer>();

//Conexão RabbitMQ
builder.Services.AddSingleton<IConnection>(sp =>
{
    var factory = new ConnectionFactory
    {
        HostName = builder.Configuration["RabbitMQ:Host"] ?? "localhost",
        UserName = builder.Configuration["RabbitMQ:User"] ?? "guest",
        Password = builder.Configuration["RabbitMQ:Password"] ?? "guest"
    };
    return factory.CreateConnectionAsync().GetAwaiter().GetResult();
});

var app = builder.Build();

app.MapDefaultEndpoints();

app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.Title = "Fintech API";
    options.Theme = ScalarTheme.DeepSpace;
});

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseExceptionHandler();
app.MapControllers();
app.Run();

