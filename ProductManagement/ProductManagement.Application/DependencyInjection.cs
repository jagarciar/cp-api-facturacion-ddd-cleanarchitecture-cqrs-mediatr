using Microsoft.Extensions.DependencyInjection;
using ProductManagement.Application.Handlers;

namespace ProductManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            //services.AddScoped<CommandCreateProductHandler>();
            //services.AddScoped<CommandDeleteProductHandler>();
            //services.AddScoped<QueryGetAllProductsHandler>();
            //services.AddScoped<QueryGetProductByIdHandler>();
            //services.AddScoped<CommandUpdateProductHandler>();
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
            services.AddAutoMapper(cfg=>{ },
            typeof(DependencyInjection));
            return services;
        }
    }
}
