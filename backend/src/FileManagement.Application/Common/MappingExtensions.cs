namespace FileManagement.Application.Common;

using FileManagement.Domain.Entities;

public static class MappingExtensions
{
    public static FileDto ToDto(this StoredFile source) =>
        new(source.Name, source.Size, source.ContentType, source.UploadedAt);
}