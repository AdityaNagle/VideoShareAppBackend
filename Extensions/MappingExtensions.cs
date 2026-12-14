using VideoShare.Api.DTOs;
using VideoShare.Api.Models;

namespace VideoShare.Api.Extensions;

public static class MappingExtensions
{
    public static UserDto ToDto(this User user) =>
        new(
            user.Id,
            user.Username,
            user.Email,
            user.AvatarUrl,
            user.Bio,
            user.CreatedAt
        );

    public static VideoAuthorDto ToAuthorDto(this User user) =>
        new(
            user.Id,
            user.Username,
            user.AvatarUrl
        );

    public static VideoDto ToDto(this Video video, Guid? currentUserId)
    {
        var tags = string.IsNullOrWhiteSpace(video.Tags)
            ? Array.Empty<string>()
            : video.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return new VideoDto(
            video.Id,
            video.Title,
            video.Description,
            video.CloudinaryPublicId,
            video.VideoUrl,
            video.ThumbnailUrl,
            video.DurationSeconds,
            video.ViewsCount,
            video.Likes.Count,
            video.Comments.Count,
            currentUserId.HasValue && video.Likes.Any(l => l.UserId == currentUserId.Value),
            tags,
            video.CreatedAt,
            video.User.ToAuthorDto()
        );
    }

    public static CommentDto ToDto(this Comment comment) =>
        new(
            comment.Id,
            comment.VideoId,
            comment.Content,
            comment.CreatedAt,
            comment.User.ToAuthorDto()
        );
}
