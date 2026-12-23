namespace CollectionPlatform.Api.Shared.Discovery;

internal static class DiscoveryExtensions
{
    public static IServiceCollection AddDiscoveredServices(this IServiceCollection services)
    {
        foreach (var type in GetConcreteTypes())
        {
            if (typeof(IScopedService).IsAssignableFrom(type)) Register(services, type, ServiceLifetime.Scoped);
            if (typeof(ISingletonService).IsAssignableFrom(type)) Register(services, type, ServiceLifetime.Singleton);
        }

        return services;
    }

    public static IEndpointRouteBuilder MapDiscoveredEndpoints(this IEndpointRouteBuilder app)
    {
        foreach (var type in GetConcreteTypes().Where(type => typeof(IEndpoint).IsAssignableFrom(type)))
        {
            var endpoint = (IEndpoint)Activator.CreateInstance(type)!;
            endpoint.MapEndpoint(app);
        }

        return app;
    }

    private static IEnumerable<Type> GetConcreteTypes() =>
        typeof(DiscoveryExtensions).Assembly
            .GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false });

    private static void Register(IServiceCollection services, Type implementationType, ServiceLifetime lifetime)
    {
        services.Add(new ServiceDescriptor(implementationType, implementationType, lifetime));

        foreach (var serviceType in implementationType.GetInterfaces().Where(IsDiscoverableServiceInterface))
        {
            services.Add(new ServiceDescriptor(serviceType, implementationType, lifetime));
        }
    }

    private static bool IsDiscoverableServiceInterface(Type serviceType) =>
        serviceType != typeof(IScopedService)
        && serviceType != typeof(ISingletonService)
        && serviceType.Namespace?.StartsWith("CollectionPlatform.Api", StringComparison.Ordinal) == true;
}
