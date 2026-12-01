namespace ScanApp.Models;

public sealed record PdfLibraryLoadResult(
    IReadOnlyList<PdfLibraryEntry> Entries,
    string? MetadataWarning);
