namespace DocumentProcessor.Web.Models;

/// <summary>Read model for displaying documents in the UI.</summary>
public sealed record DocumentDto
{
    public Guid Id { get; init; }
    public required string OriginalFileName { get; init; }
    public required string FileExtension { get; init; }
    public long FileSize { get; init; }
    public required string ContentType { get; init; }
    public DateTimeOffset UploadedAt { get; init; }
    public DocumentStatus Status { get; init; }
    public string? Summary { get; init; }
}
