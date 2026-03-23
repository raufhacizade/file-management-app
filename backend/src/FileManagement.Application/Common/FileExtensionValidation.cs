namespace FileManagement.Application.Common;

public static class FileExtensionValidation
{
    private const string InvalidExtensionMessage = "Unsupported file type. Allowed extensions: .pdf, .jpeg, .txt.";

    private static readonly HashSet<string> AllowedExtensions = new(
        new[]
        {
            ToExtension(AllowedFileExtension.Pdf),
            ToExtension(AllowedFileExtension.Jpeg),
            ToExtension(AllowedFileExtension.Txt)
        },
        StringComparer.OrdinalIgnoreCase);

    public static void EnsureAllowed(string fileName)
    {
        var extension = Path.GetExtension(fileName);

        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new ApplicationValidationException(InvalidExtensionMessage);
        }
    }

    private static string ToExtension(AllowedFileExtension extension) => extension switch
    {
        AllowedFileExtension.Pdf => ".pdf",
        AllowedFileExtension.Jpeg => ".jpeg",
        AllowedFileExtension.Txt => ".txt",
        _ => throw new ArgumentOutOfRangeException(nameof(extension), extension, "Unknown extension value.")
    };
}