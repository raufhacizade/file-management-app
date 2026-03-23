namespace FileManagement.Infrastructure;

using Azure.Storage.Blobs;
using FileManagement.Application.Abstractions;
using FileManagement.Infrastructure.Options;
using FileManagement.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var options = new AzureBlobStorageOptions
        {
            ConnectionString = configuration[AzureBlobStorageOptions.ConnectionStringKey],
            ContainerName = configuration[AzureBlobStorageOptions.ContainerNameKey]
        };

        if (string.IsNullOrWhiteSpace(options.ConnectionString) || string.IsNullOrWhiteSpace(options.ContainerName))
        {
            services.AddSingleton<IFileStorage, InMemoryFileStorage>();
            return services;
        }

        services.AddSingleton(_ => new BlobContainerClient(options.ConnectionString, options.ContainerName));
        services.AddSingleton<IFileStorage, AzureBlobFileStorage>();

        return services;
    }
}