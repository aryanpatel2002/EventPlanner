using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using EventPlanner.Api.Data;
using EventPlanner.Api.Entities;
using EventPlanner.Api.Mapping;
using EventPlanner.Api.Repositories;
using EventPlanner.Api.Repositories.Impl;
using EventPlanner.Api.Services.Interfaces;
using EventPlanner.Api.Services.Impl;
using EventPlanner.Api.Services.Email;
using EventPlanner.Api.Services.Calendar;
using EventPlanner.Api.Services.TemplateHelpers;


var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;
var env = builder.Environment;

// --- DB: MySQL (Pomelo) ----------------
var mysqlConn = configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(mysqlConn))
    throw new Exception("DefaultConnection not configured in appsettings.json");

services.AddDbContext<AppDbContext>(options =>
{
    var serverVersion = new MySqlServerVersion(new Version(8, 0, 30)); // adjust to your server
    options.UseMySql(mysqlConn, serverVersion, mysqlOptions => mysqlOptions.EnableRetryOnFailure());
});

// --- Custom Authentication (no Identity) -----

// --- JWT Authentication -----------------
var jwtKey = configuration["Jwt:Key"] ?? throw new Exception("Jwt:Key missing");
var jwtIssuer = configuration["Jwt:Issuer"];
var jwtAudience = configuration["Jwt:Audience"];
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = !env.IsDevelopment();
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30),

        // ensure role and name identifier mapping
        NameClaimType = ClaimTypes.NameIdentifier,
        RoleClaimType = ClaimTypes.Role
    };
});

// --- Controllers / JSON ------------------
services.AddControllers()
    .AddNewtonsoftJson(opt => opt.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

// --- AutoMapper --------------------------
services.AddAutoMapper(typeof(AutoMapperProfile));

// --- TemplateRenderer (Email templates) ---
var templatesFolder = Path.Combine(builder.Environment.ContentRootPath, "EmailTemplates");
services.AddSingleton(new TemplateRenderer(templatesFolder));

// --- Email & Calendar services (implementations) ---
services.AddScoped<EventPlanner.Api.Services.Interfaces.IEmailService, EmailService>();
services.AddScoped<EventPlanner.Api.Services.Interfaces.ICalendarService, GoogleCalendarService>();

// --- App Services (business) -------------
services.AddScoped<EventPlanner.Api.Services.Interfaces.IEventService, EventPlanner.Api.Services.Impl.EventService>();
services.AddScoped<EventPlanner.Api.Services.Interfaces.IRsvpService, EventPlanner.Api.Services.Impl.RsvpService>();

// --- Repositories ------------------------
services.AddScoped<IEventRepository, EventRepository>();
services.AddScoped<IRsvpRepository, RsvpRepository>();
services.AddScoped<IUserRepository, UserRepository>();
services.AddScoped<IAttachmentRepository, AttachmentRepository>();
services.AddScoped<IGuestRepository, GuestRepository>();

// --- Swagger (with JWT) -------------------
services.AddEndpointsApiExplorer();
services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "EventPlanner API", Version = "v1" });
    
    // Add JWT Authentication
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// --- CORS -------------------------------
services.AddCors(opts =>
{
    opts.AddPolicy("DefaultCorsPolicy", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// --- Middleware --------------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/error");
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseCors("DefaultCorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
