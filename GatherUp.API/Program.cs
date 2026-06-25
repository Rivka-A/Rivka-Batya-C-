using GatherUp.API.Middleware;
using GatherUp.BL.Services;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;
using GatherUp.Infrastructure.Data;
using GatherUp.Infrastructure.Services;
using GatherUp.Infrastructure.XML;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- JWT ---
var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddControllers(options =>
{
    options.Filters.Add<GatherUp.API.Middleware.NotificationWiringFilter>();
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "הכנס JWT טוקן: Bearer {token}",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

// --- XML Repositories ---
var xmlFolder = Path.Combine(builder.Environment.ContentRootPath, "XmlData");
var receiptsFolder = Path.Combine(xmlFolder, "Receipts");
Directory.CreateDirectory(xmlFolder);
Directory.CreateDirectory(receiptsFolder);

builder.Services.AddSingleton<IRepository<Event>>(_ => new XmlRepository<Event>(xmlFolder));
builder.Services.AddSingleton<IRepository<Participant>>(_ => new XmlRepository<Participant>(xmlFolder));
builder.Services.AddSingleton<IRepository<EventManager>>(_ => new XmlRepository<EventManager>(xmlFolder));
builder.Services.AddSingleton<IRepository<EventHost>>(_ => new XmlRepository<EventHost>(xmlFolder));
builder.Services.AddSingleton<IRepository<VendorAllocation>>(_ => new XmlRepository<VendorAllocation>(xmlFolder));
builder.Services.AddSingleton<IRepository<Poll>>(_ => new XmlRepository<Poll>(xmlFolder));
builder.Services.AddSingleton<IRepository<ReceiptDetails>>(_ => new ReceiptXmlRepository(xmlFolder, receiptsFolder));

// --- Email & BL Services ---
var emailLogPath = Path.Combine(builder.Environment.ContentRootPath, "emails.log");
builder.Services.AddSingleton<IEmailService>(_ => new FileEmailService(emailLogPath));

builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ParticipantService>();
builder.Services.AddScoped<PollService>();
builder.Services.AddScoped<FinanceService>();
builder.Services.AddScoped<NotificationWiringService>();
builder.Services.AddScoped<GatherUp.API.Middleware.NotificationWiringFilter>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var eventRepo = services.GetRequiredService<IRepository<Event>>();
    if (!eventRepo.GetAll().Any())
    {
        InitializeData.Initialize(
            eventRepo,
            services.GetRequiredService<IRepository<Participant>>(),
            services.GetRequiredService<IRepository<EventManager>>(),
            services.GetRequiredService<IRepository<EventHost>>(),
            services.GetRequiredService<IRepository<VendorAllocation>>(),
            services.GetRequiredService<IRepository<Poll>>());
    }
}

// --- Pipeline ---
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
