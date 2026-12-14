using System.ComponentModel.DataAnnotations;

namespace VideoShare.Api.DTOs;

public record UploadSignatureRequest(
    [MaxLength(120)] string? Folder,
    [MaxLength(180)] string? PublicId
);

public record UploadSignatureResponse(
    string Signature,
    long Timestamp,
    string ApiKey,
    string CloudName,
    string Folder,
    string? PublicId,
    string UploadUrl
);
