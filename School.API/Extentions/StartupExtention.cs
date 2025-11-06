// <copyright file="StartupExtention.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>1-05-2024</date>
// <summary>Startup Extentions</summary>

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using School.DB.Context;
using School.DB.Infrastructure;
using School.JWT;
using School.Master.Services;
using School.Repository;
using School.Send.Services.Implementation;
using School.Send.Services.Interface;
using School.Tenant.Service;
using System.Text;

namespace School.API
{
    /// <summary>
    /// This class contains extention methods for the startup class
    /// </summary>
    public static class StartupExtention
    {
        /// <summary>
        /// Set the database context
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public static void SetDbContext(this IServiceCollection services, IConfigurationRoot configuration)
        {
            IServiceProvider serviceProvider = services.BuildServiceProvider();
            IMasterTenantService masterTenantService = (IMasterTenantService)serviceProvider.GetService(typeof(IMasterTenantService))!;
            services.AddDbContext<TenantContext>(options => options.UseSqlServer(configuration.GetConnectionString("TenantConnection"), sqlOptions => {
                sqlOptions.MigrationsAssembly("School.DB");
            }));
            services.AddDbContext<MasterContext>(options => options.UseSqlServer(configuration.GetConnectionString("MasterConnection"), sqlOptions => {
                sqlOptions.MigrationsAssembly("School.DB");
            }));
        }

        /// <summary>
        /// Set service dependencies
        /// </summary>
        /// <param name="services"></param>
        public static void SetServiceDependencies(this IServiceCollection services)
        {
            SetScopedService(services);
            SetSingletonService(services);
            SetTransientServices(services);
        }

        /// <summary>
        /// Set scoped services
        /// </summary>
        /// <param name="services"></param>
        public static void SetScopedService(IServiceCollection services)
        {
            services.AddScoped(typeof(IService<,>), typeof(Service<,>));
            services.AddScoped(typeof(IMasterService<,>), typeof(MasterService<,>));
            services.AddScoped(typeof(IJwtService<,>), typeof(JwtService<,>));
            services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));
            services.AddScoped(typeof(IUnitOfWork<>), typeof(UnitOfWork<>));
            services.AddScoped(typeof(IDbFactory<>), typeof(DbFactory<>));
            services.AddScoped(typeof(IMasterTenantService), typeof(MasterTenantService));
            services.AddScoped<ISchoolService, SchoolService>();
            services.AddScoped<IAuthService, AuthService>();
        }

        /// <summary>
        /// Set Singleton services
        /// </summary>
        /// <param name="services"></param>
        public static void SetSingletonService(this IServiceCollection services)
        {
            services.AddSingleton<IJwtAuthManager, JwtAuthManager>();
            services.AddSingleton<IErrorLogService, ErrorLogService>();
            services.AddSingleton<ISendService, SendService>();
        }


        /// <summary>
        /// Set transient services
        /// </summary>
        /// <param name="services"></param>
        public static void SetTransientServices(this IServiceCollection services)
        {
            services.AddTransient<IJwtAuthManager, JwtAuthManager>();
        }

        /// <summary>
        /// Set authentication
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public static void SetAuthentication(this IServiceCollection services, IConfigurationRoot configuration)
        {
            JwtTokenConfig.Secret = configuration.GetSection("jwtTokenConfig:secret").Value;
            JwtTokenConfig.Issuer = configuration.GetSection("jwtTokenConfig:issuer").Value;
            JwtTokenConfig.Audience = configuration.GetSection("jwtTokenConfig:audience").Value;
            JwtTokenConfig.AccessTokenExpiration = Convert.ToInt32(configuration.GetSection("jwtTokenConfig:accessTokenExpiration").Value);
            JwtTokenConfig.RefreshTokenExpiration = Convert.ToInt32(configuration.GetSection("jwtTokenConfig:refreshTokenExpiration").Value);
            JwtTokenConfig.AuthAppUrl = configuration.GetSection("AppConfig:AuthAppUrl").Value;

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = true;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = JwtTokenConfig.Issuer,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(JwtTokenConfig.Secret!)),
                    ValidAudience = JwtTokenConfig.Audience,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });
        }
    }
}
