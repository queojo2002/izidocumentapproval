using Microsoft.Extensions.DependencyInjection;

namespace IZI.DA.Presentation.Validation;

public static class ValidationServiceCollectionExtension
{
    public static void ValidationRegisterServices(this IServiceCollection services)
    {
        services.AddTransient<ValidatorProvider>();

    }
}

