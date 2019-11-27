using EFlow.Core.Credential;
using EFlow.Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Services
{
    public static class ServiceRegister
    {
        public static IServiceCollection AddEFlowService(this IServiceCollection services)
        {
            services.AddScoped(typeof(ICredentialService), typeof(CredentialService));
            services.AddScoped(typeof(IPackageService), typeof(PackageService));
            services.AddScoped(typeof(IDiagramGroupService), typeof(DiagramGroupService));
            services.AddScoped(typeof(IMailGroupService), typeof(MailGroupService));
            services.AddScoped(typeof(IDiagramService), typeof(DiagramService));
            return services;
        }
    }
}
