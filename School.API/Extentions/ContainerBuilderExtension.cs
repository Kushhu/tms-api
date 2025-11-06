// <copyright file="StartupExtention.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>1-05-2024</date>
// <summary>Startup Extentions</summary>

using Autofac;
using Autofac.Extensions.DependencyInjection;
using School.Data.Entities;
using School.DB.Context;
using School.JWT;
using School.Master.Services;
using School.Repository;
using School.Send.Services.Implementation;
using School.Tenant.Service;

namespace School.API.Extentions
{
    /// <summary>
    /// Autofac Container Builder class
    /// </summary>
    public static class ContainerBuilderExtension
    {
        /// <summary>
        /// Create Container
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IContainer CreateContainer(this ContainerBuilder builder, IServiceCollection services)
        {
            builder.Populate(services);
            builder.RegisterType();
            return builder.Build();
        }

        /// <summary>
        /// Register Type
        /// </summary>
        /// <param name="builder"></param>
        public static void RegisterType(this ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(typeof(Repository<ErrorLog, TenantContext>).Assembly)
                .Where(t => t.Name.EndsWith("Repository"))
                .AsImplementedInterfaces().InstancePerDependency();

            builder.RegisterAssemblyTypes(typeof(Repository<ErrorLog, MasterContext>).Assembly)
                .Where(t => t.Name.EndsWith("Repository"))
                .AsImplementedInterfaces().InstancePerDependency();

            builder.RegisterAssemblyTypes(typeof(Service<ErrorLog, TenantContext>).Assembly)
                .Where(t => t.Name.EndsWith("Service"))
                .AsImplementedInterfaces().InstancePerDependency();

            builder.RegisterAssemblyTypes(typeof(MasterService<ErrorLog, MasterContext>).Assembly)
                .Where(t => t.Name.EndsWith("Service"))
                .AsImplementedInterfaces().InstancePerDependency();

            builder.RegisterAssemblyTypes(typeof(JwtService<RefreshToken, TenantContext>).Assembly)
               .Where(t => t.Name.EndsWith("Service"))
               .AsImplementedInterfaces().InstancePerDependency();

            builder.RegisterAssemblyTypes(typeof(SendService).Assembly)
               .Where(t => t.Name.EndsWith("Service"))
               .AsImplementedInterfaces().InstancePerDependency();
        }
    }
}
