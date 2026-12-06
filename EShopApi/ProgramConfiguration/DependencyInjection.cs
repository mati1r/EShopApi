using Core;
using Core.IServices;
using Core.IServices.Anonymus;
using Core.IServices.Anonymus.Payment;
using Core.IServices.Infrastructure.ExternalApi.Payment;
using Core.IServices.User;
using Core.Services.Anonymus;
using Core.Services.Anonymus.Payment;
using Core.Services.UserServices;
using Infrastracture.Data;
using Infrastracture.ExternalApi.Payment;

namespace Application.ProgramConfiguration;

public static class DependencyInjection
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, Core.Services.AuthService>();
        services.AddScoped(typeof(IRepository<>), typeof(EntityFrameworkRepository<>));

        return services;
    }

    public static IServiceCollection AddAdminServices(this IServiceCollection services)
    {
        services.AddScoped<Core.IServices.Admin.ICategoryService, Core.Services.Admin.CategoryService>();
        services.AddScoped<Core.IServices.Admin.ISubcategoryService, Core.Services.Admin.SubcategoryService>();
        services.AddScoped<Core.IServices.Admin.IFilterTypeService, Core.Services.Admin.FilterTypeService>();
        services.AddScoped<Core.IServices.Admin.IProductTypeService, Core.Services.Admin.ProductTypeService>();
        services.AddScoped<Core.IServices.Admin.IProductElementService, Core.Services.Admin.ProductElementService>();
        services.AddScoped<Core.IServices.Admin.IProductValueService, Core.Services.Admin.ProductValueService>();
        services.AddScoped<Core.IServices.Admin.IProductService, Core.Services.Admin.ProductService>();
        services.AddScoped<Core.IServices.Admin.IProductPhotosService, Core.Services.Admin.ProductPhotosService>();
        services.AddScoped<Core.IServices.Admin.IProductDescriptionService, Core.Services.Admin.ProductDescriptionService>();
        services.AddScoped<Core.IServices.Admin.ISubcategoryRefProductTypeService, Core.Services.Admin.SubcategoryRefProductTypeService>();

        return services;
    }

    public static IServiceCollection AddAnonymusServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IPaymentCommonService, PaymentCommonService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentMocProcessService, PaymentMocProcessService>();

        return services;
    }

    public static IServiceCollection AddUserServices(this IServiceCollection services)
    {
        services.AddScoped<IHistoryService, HistoryService>();
        services.AddScoped<IProfileService, ProfileService>();

        return services;
    }

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IPaymentMocService, PaymentMocApi>();

        return services;
    }
}
