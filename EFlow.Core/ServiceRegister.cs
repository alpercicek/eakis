using Microsoft.Extensions.DependencyInjection;

namespace EFlow.Core
{
    public static class ServiceRegister
    {
        public static IServiceCollection AddEFlowCore(this IServiceCollection services)
        {
            services.AddSingleton(typeof(IEncrypt), typeof(Encrypt));
            services.AddSingleton(typeof(IMailProvider),typeof(MailProvider));
            return services;
        }
    }
}
