
using Microsoft.EntityFrameworkCore;
using SupplyForge.App.Interfaces;
using SupplyForge.App.Services;
using SupplyForge.Database;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SupplyForge.Domain.Policies;
namespace SupplyForge
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            var redisConfig = builder.Configuration.GetSection("Redis");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

            // Registrar servicios
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IJwtService, JwtService>();
            builder.Services.AddScoped<ITelemetryService, TelemetryService>();
            builder.Services.AddRedisCache(builder.Configuration);

            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            builder.Services.AddScoped<ICurrentUser, CurrentUser>();


            builder.Services.AddAuthorizationBuilder()
            .AddPolicy("permissions.update", policy =>
            policy.Requirements.Add(new PermissionPolicy("permissions.update")));
            builder.Services.AddAuthorizationBuilder()
            .AddPolicy("permissions.delete", policy =>
            policy.Requirements.Add(new PermissionPolicy("permissions.delete")));
            builder.Services.AddAuthorizationBuilder()
            .AddPolicy("permissions.create", policy =>
            policy.Requirements.Add(new PermissionPolicy("permissions.create")));
            builder.Services.AddAuthorizationBuilder()
            .AddPolicy("permissions.update", policy =>
            policy.Requirements.Add(new PermissionPolicy("permissions.read")));

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // Configurar JWT
            var jwtSecret = builder.Configuration["Jwt:Secret"];
            var jwtIssuer = builder.Configuration["Jwt:Issuer"];
            var jwtAudience = builder.Configuration["Jwt:Audience"];

            if (!string.IsNullOrEmpty(jwtSecret))
            {
                var key = Encoding.UTF8.GetBytes(jwtSecret);

                builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = true,
                        ValidIssuer = jwtIssuer,
                        ValidateAudience = true,
                        ValidAudience = jwtAudience,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });
            }

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseCors("AllowFrontend");

            // app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
