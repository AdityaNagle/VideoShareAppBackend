using System.ComponentModel.DataAnnotations;

namespace VideoShare.Api.DTOs;

public record VideoAuthorDto(
    Guid Id,
    string Username,
    string? AvatarUrl
);

public record VideoDto(
    Guid Id,
    string Title,
    string? Description,
    string CloudinaryPublicId,
    string VideoUrl,
    string? ThumbnailUrl,
    double DurationSeconds,
    long ViewsCount,
    int LikesCount,
    int CommentsCount,
    bool IsLikedByCurrentUser,
    string[] Tags,
    DateTime CreatedAt,
    VideoAuthorDto Author
);

public record PagedVideosResponse(
    IReadOnlyList<VideoDto> Items,
    int TotalCount,
    int Page,
    int PageSize
);

public record CreateVideoRequest(
    [Required, MinLength(2), MaxLength(140)] string Title,
    [MaxLength(4000)] string? Description,
    [Required, MaxLength(255)] string CloudinaryPublicId,
    [Required, Url, MaxLength(1000)] string VideoUrl,
    [MaxLength(1000)] string? ThumbnailUrl,
    [Range(0, 86400)] double DurationSeconds,
    string[]? Tags
);

public record VideoViewResponse(
    Guid VideoId,
    long ViewsCount
);

public record VideoLikeResponse(
    Guid VideoId,
    int LikesCount,
    bool IsLikedByCurrentUser
);

public record CommentDto(
    Guid Id,
    Guid VideoId,
    string Content,
    DateTime CreatedAt,
    VideoAuthorDto Author
);

public record CreateCommentRequest(
    [Required, MinLength(1), MaxLength(2000)] string Content
);
