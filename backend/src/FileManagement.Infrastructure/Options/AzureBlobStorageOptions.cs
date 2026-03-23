namespace FileManagement.Infrastructure.Options;

public sealed class AzureBlobStorageOptions
{
    public const string ConnectionStringKey = "AZURE_STORAGE_CONNECTION_STRING";
    public const string ContainerNameKey = "AZURE_STORAGE_CONTAINER_NAME";

    public string? ConnectionString { get; init; }
    public string? ContainerName { get; init; }
}