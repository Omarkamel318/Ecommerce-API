using ECommerce.API.Helper.ValidationResult;
using ECommerce.API.Middlewares;
using ECommerce.Application;
using ECommerce.Application.IRepository;
using ECommerce.Application.IServices;
using ECommerce.Application.IServices.Auth;
using ECommerce.Application.IServices.Carts;
using ECommerce.Application.IServices.Products;
using ECommerce.Application.Mapping_Profiles;
using ECommerce.Application.Services.Carts;
using ECommerce.Application.Services.Products;
using ECommerce.Application.Validators;
using ECommerce.Infrastructure;
using ECommerce.Infrastructure.Contexts;
using ECommerce.Infrastructure.Identity;
using ECommerce.Infrastructure.Identity.Models;
using ECommerce.Infrastructure.Identity.Services;
using ECommerce.Infrastructure.Storage;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Context;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using System.Text;

namespace ECommerce.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            builder.Services.AddDbContext<ApplicationDbContext>(options
                => options.UseSqlServer(
                    builder.Configuration.GetConnectionString("default"),
                    b=>b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            );

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IImageService,ImageService>();
            builder.Services.AddAutoMapper(typeof(ProductMappingProfile).Assembly);


            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IGenderService, GenderService>();
            builder.Services.AddScoped<IDiscountService, DiscountService>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<ICartService, CartService>();
            //********************************* validation **********************
            builder.Services.AddValidatorsFromAssemblyContaining<ProductRequestValidator>();

            builder.Services.AddFluentValidationAutoValidation(config =>
            {
                config.DisableBuiltInModelValidation = true;
                config.EnableFormBindingSourceAutomaticValidation = true;
                config.OverrideDefaultResultFactoryWith<ApiResponseValidationResultFactory>();
            });
            //*********************************************************************
            //*************************** serilog/sink ****************************
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .CreateLogger();

            builder.Host.UseSerilog();  // tell ASP.NET Core: "use Serilog instead of built-in logging"

            //*********************************************************************

            //**************************** Auth ***********************************

            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>(
                option =>
                {
                    option.Password.RequiredLength = 8;
                    option.Password.RequireNonAlphanumeric = false;
                    option.Password.RequireUppercase = true;
                    option.Password.RequireDigit = true;
                    option.User.RequireUniqueEmail = true;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(option =>
            {
                option.MapInboundClaims = false;    //Don't touch my claim names,
                JwtSettings jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();

                option.TokenValidationParameters = new TokenValidationParameters
                {
                    
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                    
                };
            });

            //*********************************************************************



            var app = builder.Build();

            // Configure the HTTP request pipeline.

            //*************************** serilog/sink ****************************
            app.Use(async (context, next) =>
            {
                string correlationId = context.TraceIdentifier;
                //context.Response.Headers.Append("X-Correlation-Id", correlationId);

                using (LogContext.PushProperty("CorrelationId", correlationId))
                {
                    await next(context);
                }
            });
            //***********************************************************************


            app.UseMiddleware<ExceptionHandlingMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.Run();
        }
    }
}
