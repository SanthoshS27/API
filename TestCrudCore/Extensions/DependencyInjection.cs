using TestCrudCore.Data;

namespace TestCrudCore.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppcationService(this IServiceCollection service)
        {
            service.AddSingleton<DapperContext>();
            service.AddScoped<IJwtService, JwtService>();
            return service;
        }
    }
}