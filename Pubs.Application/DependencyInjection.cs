using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Pubs.Application.publishers;
using Pubs.Application.Publishers;

namespace Pubs.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register your application services here
            services.AddScoped<GetPublisherByIdUseCase>();
            services.AddScoped<CreatePublisherUseCase>();
            services.AddScoped<UpdatePublisherUseCase>();
            services.AddScoped<DeleteAuthorUseCase>();
            return services;
        }
    }
}
