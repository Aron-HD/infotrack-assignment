using InfoTrack.SearchRanking.Repositories;

namespace InfoTrack.SearchRanking.Extensions;

/// <summary>
/// Extension methods for configuring repository services
/// </summary>
public static class RepositoryServiceExtensions
{
    /// <summary>
    /// Add repository services to the DI container
    /// </summary>
    public static IServiceCollection AddRepositories(
        this IServiceCollection services, 
        RepositoryType repositoryType = RepositoryType.InMemory)
    {
        return repositoryType switch
        {
            RepositoryType.InMemory => services.AddInMemoryRepositories(),
            _ => throw new ArgumentOutOfRangeException(nameof(repositoryType))
        };
    }

    /// <summary>
    /// Add in-memory repository implementation
    /// </summary>
    public static IServiceCollection AddInMemoryRepositories(this IServiceCollection services)
    {
        services.AddSingleton<ISearchHistoryRepository, InMemorySearchHistoryRepository>();
        return services;
    }
}

/// <summary>
/// Repository implementation types
/// </summary>
public enum RepositoryType
{
    /// <summary>
    /// In-memory storage (for testing)
    /// </summary>
    InMemory
}
