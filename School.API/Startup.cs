// <copyright file="Startup.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>1-05-2024</date>
// <summary>Startup Class</summary>

using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi.Models;
using School.API.Extentions;
using School.Data.Models;
using School.DB.Context;
using School.DB.Infrastructure;
using School.JWT;
using System.Reflection;
using Hangfire;
using OpenTelemetry.Metrics;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using School.Tenant.Service.Services.Implementation;

namespace School.API
{
    /// <summary>
    /// Startup class that configure service and build the app
    /// </summary>
    public class Startup
    {
        /// <summary>
        /// Autofac container
        /// </summary>
        public Autofac.IContainer? _container { get; private set; }

        /// <summary>
        /// Appsettings Configurations
        /// </summary>
        public IConfigurationRoot _configuration { get; }

        /// <summary>
        /// HttpContextAccessor Property
        /// </summary>
        private static IHttpContextAccessor? _httpContextAccessor { get; set; }

        /// <summary>
        /// AllowCors
        /// </summary>
        private readonly string _allowCors = "AllowCors";

        /// <summary>
        /// Tenant Database Connection String
        /// </summary>
        private string? TenantConnectionString
        {
            get
            {
                return _configuration.GetConnectionString("TenantConnection");
            }
        }

        /// <summary>
        /// Master Database Connection String
        /// </summary>
        private string? MasterConnectionString
        {
            get
            {
                return _configuration.GetConnectionString("MasterConnection");
            }
        }

        /// <summary>
        /// Constructor of the Startup class
        /// </summary>
        /// <param name="env"></param>
        public Startup(IWebHostEnvironment env)
        {
            Console.WriteLine("Environment: " + env.EnvironmentName);
            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            _configuration = builder.Build();
            if(FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile("firebase-config.json")
                });
            }
        }

        /// <summary>
        /// Configure the service dependencies
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public IServiceProvider ConfigureServices(IServiceCollection services)
        {
            SetAppConfig(services);
            services.SetDbContext(_configuration);
            services.AddSingleton<IConfiguration>(_configuration);
            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddCors(options =>
            {
                options.AddPolicy(name: _allowCors,
                                  builder =>
                                  {
                                      builder.AllowAnyOrigin();
                                      builder.AllowAnyHeader();
                                      builder.AllowAnyMethod();
                                  });
            });
            services.AddMvc()
                    .AddJsonOptions(o =>
                    {
                        o.JsonSerializerOptions.PropertyNamingPolicy = null;
                        o.JsonSerializerOptions.DictionaryKeyPolicy = null;
                    });
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
                options.CustomSchemaIds(type => type.FullName);
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = @"JWT Authorization header using the Bearer scheme. \r\n\r\n 
                      Enter 'Bearer' [space] and then your token in the text input below.
                      \r\n\r\nExample: 'Bearer 12345abcdef'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header,
                        },
                        new List<string>()
                    }
                });

                // Add support for XML comments
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);
            });

            // Add open telemetry service
            services.AddOpenTelemetry()
                .WithMetrics(builder =>
                {
                    builder.AddPrometheusExporter();
                    builder.AddAspNetCoreInstrumentation();
                    builder.AddHttpClientInstrumentation();

                    // Registering specific meters
                    builder.AddMeter("Microsoft.AspNetCore.Hosting");
                    builder.AddMeter("Microsoft.AspNetCore.Routing");
                    builder.AddMeter("Microsoft.AspNetCore.Diagnostics");
                    builder.AddMeter("Microsoft.AspNetCore.RateLimiting");
                    builder.AddMeter("Microsoft.AspNetCore.HeaderParsing");
                    builder.AddMeter("Microsoft.AspNetCore.Http.Connections");
                    builder.AddMeter("Microsoft.AspNetCore.Server.Kestrel");

                    // Custom histogram configuration for request duration
                    builder.AddView("http.server.request.duration",
                        new ExplicitBucketHistogramConfiguration
                        {
                            Boundaries = new double[] { 0, 0.005, 0.01, 0.025, 0.05,
                            0.075, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10 }
                        });
                });

            services.AddRazorPages().AddMvcOptions(options => options.EnableEndpointRouting = false);
            services.AddSession();
            services.AddHealthChecks();
            services.SetAuthentication(_configuration);
            services.SetServiceDependencies();
            services.AddHostedService<JwtRefreshTokenCache>();

            services.AddHangfire(configuration =>
                configuration.UseSqlServerStorage(TenantConnectionString));

            services.AddHangfireServer();

            // create a Autofac container builder
            var builder = new ContainerBuilder();
            builder.Register(ctx => GetCaller()).As<ICallerService>().InstancePerDependency();
            _container = builder.CreateContainer(services);


            return new AutofacServiceProvider(_container);
        }

        /// <summary>
        /// Setup of the App Config
        /// </summary>
        /// <param name="services"></param>
        private void SetAppConfig(IServiceCollection services)
        {
            AppConfig? appConfig = _configuration.GetSection("AppConfig").Get<AppConfig>();
            appConfig!.TenantConnectionString = TenantConnectionString!;
            appConfig!.MasterConnectionString = MasterConnectionString!;
            services.AddSingleton(typeof(IAppConfig), appConfig);
        }

        /// <summary>
        /// Configure the App
        /// </summary>
        /// <param name="app"></param>
        /// <param name="env"></param>
        /// <param name="httpContextAccessor"></param>
        /// <param name="tenantContext"></param>
        /// <param name="masterContext"></param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor, MasterContext masterContext, TenantContext tenantContext)
        {
            _httpContextAccessor = httpContextAccessor;

            using (var serviceScope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                serviceScope.ServiceProvider.GetService<TenantContext>()!.Database.Migrate();
                serviceScope.ServiceProvider.GetService<MasterContext>()!.Database.Migrate();
            }

            app.UseStaticFiles();
            app.UseCors(_allowCors);
            app.UseAuthentication();
            app.UseAuthorization();

            // Enable swagger only for development and staging
            if (env.EnvironmentName.Equals("Development") || env.EnvironmentName.Equals("Staging") || env.EnvironmentName.Equals("Production"))
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "KW School API v1");
                    options.RoutePrefix = string.Empty;
                });
            }

            app.UseMiddleware<Extentions.Middlewares.ExceptionHandlerMiddleware>();
            app.UseSession();
            app.UseMvc();
            app.UseHealthChecks("/health-check");
            DbInitializer<TenantContext>.Initialize(tenantContext);
            DbInitializer<MasterContext>.Initialize(masterContext);
        }

        /// <summary>
        /// Get caller service
        /// </summary>
        /// <returns></returns>
        private static ICallerService GetCaller()
        {
            if (_httpContextAccessor == null)
            {
                return (ICallerService)new AnonymousCaller();
            }

            var principal = _httpContextAccessor.HttpContext?.User;
            var caller = principal?.Identity == null || !principal.Identity.IsAuthenticated
                ? (ICallerService)new AnonymousCaller()
                : (ICallerService)new AuthenticatedCaller(principal);

            return caller;
        }
    }
}
