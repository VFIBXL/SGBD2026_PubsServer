using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pubs.Application.publishers;
using Pubs.Application.Publishers;
using Pubs.Infrastructure.Authors;
using Pubs.Infrastructure.Publishers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace Pubs.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            // Register your infrastructure services here
            services.AddOptions<DatabaseOptions>()
                    .BindConfiguration(DatabaseOptions.SectionName)
                    //.ValidateDataAnnotations()
                    .ValidateOnStart();

            services.AddSingleton<IPublisherRepository, DapperPublisherRepository>();
            services.AddSingleton<IAuthorRepository, DapperAuthorRepository>();
            return services;
        }
    }
}
