using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace RefitSourceCodeGeneratorProblem;

public static class DependencyInjectionExtensions
{
    public static IHttpClientBuilder RegisterApiClient(
        this IServiceCollection services, 
        Func<IServiceProvider, RefitSettings?>? configureRefit = null)
    {
        return services
            .AddRefitClient<IApiClient>(configureRefit)
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://server.domain.com"));
    }
}