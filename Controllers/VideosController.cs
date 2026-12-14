using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoShare.Api.Data;
using VideoShare.Api.DTOs;
using VideoShare.Api.Extensions;
using VideoShare.Api.Models;

namespace VideoShare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VideosController : ControllerBase
{
    private readonly AppDbContext _db;

    public VideosController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<PagedVideosResponse>> GetVideos(
        [FromQuery] string? search = null,
        [FromQuery] string? tag = null,
        [FromQuery] string sort = "latest",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var currentUserId = User.GetUserIdOrNull();

        var query = _db.Videos
            .AsNoTracking()
            .Include(v => v.User)
            .Include(v => v.Likes)
            .Include(v => v.Comments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(v =>
                v.Title.ToLower().Contains(term) ||
                (v.Description != null && v.Description.ToLower().Contains(term)) ||
                v.Tags.ToLower().Contains(term) ||
                v.User.Username.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(tag))
        {
            var normalizedTag = tag.Trim().ToLowerInvariant();
            query = query.Where(v => v.Tags.ToLower().Contains(normalizedTag));
        }

        query = sort.Equals("popular", StringComparison.OrdinalIgnoreCase)
            ? query.OrderByDescending(v => v.ViewsCount).ThenByDescending(v => v.CreatedAt)
            : query.OrderByDescending(v => v.CreatedAt);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = items.Select(v => v.ToDto(currentUserId)).ToList();
        return Ok(new PagedVideosResponse(dtos, totalCount, page, pageSize));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VideoDto>> GetVideo(Guid id)
    {
        var currentUserId = User.GetUserIdOrNull();

        var video = await _db.Videos
            .AsNoTracking()
            .Include(v => v.User)
            .Include(v => v.Likes)
            .Include(v => v.Comments)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (video is null)
        {
            return NotFound(new { message = "Video not found." });
        }

        return Ok(video.ToDto(currentUserId));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<VideoDto>> CreateVideo([FromBody] CreateVideoRequest request)
    {
        var userId = User.GetUserIdOrNull();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var user = await _db.Users.FindAsync(userId.Value);
        if (user is null)
        {
            return Unauthorized();
        }

        var normalizedTags = request.Tags is { Length: > 0 }
            ? string.Join(",", request.Tags
                .Select(t => t.Trim().ToLowerInvariant())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct())
            : string.Empty;

        var video = new Video
        {
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            CloudinaryPublicId = request.CloudinaryPublicId.Trim(),
            VideoUrl = request.VideoUrl.Trim(),
            ThumbnailUrl = string.IsNullOrWhiteSpace(request.ThumbnailUrl) ? null : request.ThumbnailUrl.Trim(),
            DurationSeconds = request.DurationSeconds,
            Tags = normalizedTags,
            UserId = user.Id,
            User = user,
            CreatedAt = DateTime.UtcNow
        };

        _db.Videos.Add(video);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetVideo), new { id = video.Id }, video.ToDto(user.Id));
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteVideo(Guid id)
    {
        var userId = User.GetUserIdOrNull();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var video = await _db.Videos.FindAsync(id);
        if (video is null)
        {
            return NotFound();
        }

        if (video.UserId != userId.Value)
        {
            return Forbid();
        }

        _db.Videos.Remove(video);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:guid}/views")]
    public async Task<ActionResult<VideoViewResponse>> IncrementViews(Guid id)
    {
        var updated = await _db.Videos
            .Where(v => v.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(v => v.ViewsCount, v => v.ViewsCount + 1));

        if (updated == 0)
        {
            return NotFound(new { message = "Video not found." });
        }

        var viewsCount = await _db.Videos
            .Where(v => v.Id == id)
            .Select(v => v.ViewsCount)
            .FirstAsync();

        return Ok(new VideoViewResponse(id, viewsCount));
    }

    [Authorize]
    [HttpPost("{id:guid}/likes")]
    public async Task<ActionResult<VideoLikeResponse>> LikeVideo(Guid id)
    {
        var userId = User.GetUserIdOrNull();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var videoExists = await _db.Videos.AnyAsync(v => v.Id == id);
        if (!videoExists)
        {
            return NotFound(new { message = "Video not found." });
        }

        var alreadyLiked = await _db.VideoLikes
            .AnyAsync(l => l.VideoId == id && l.UserId == userId.Value);

        if (!alreadyLiked)
        {
            _db.VideoLikes.Add(new VideoLike
            {
                VideoId = id,
                UserId = userId.Value,
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();
        }

        var likesCount = await _db.VideoLikes.CountAsync(l => l.VideoId == id);
        return Ok(new VideoLikeResponse(id, likesCount, true));
    }

    [Authorize]
    [HttpDelete("{id:guid}/likes")]
    public async Task<ActionResult<VideoLikeResponse>> UnlikeVideo(Guid id)
    {
        var userId = User.GetUserIdOrNull();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var videoExists = await _db.Videos.AnyAsync(v => v.Id == id);
        if (!videoExists)
        {
            return NotFound(new { message = "Video not found." });
        }

        var existingLike = await _db.VideoLikes
            .FirstOrDefaultAsync(l => l.VideoId == id && l.UserId == userId.Value);

        if (existingLike is not null)
        {
            _db.VideoLikes.Remove(existingLike);
            await _db.SaveChangesAsync();
        }

        var likesCount = await _db.VideoLikes.CountAsync(l => l.VideoId == id);
        return Ok(new VideoLikeResponse(id, likesCount, false));
    }

    [HttpGet("{id:guid}/comments")]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> GetComments(Guid id)
    {
        var videoExists = await _db.Videos.AnyAsync(v => v.Id == id);
        if (!videoExists)
        {
            return NotFound(new { message = "Video not found." });
        }

        var comments = await _db.Comments
            .AsNoTracking()
            .Include(c => c.User)
            .Where(c => c.VideoId == id)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(comments.Select(c => c.ToDto()).ToList());
    }

    [Authorize]
    [HttpPost("{id:guid}/comments")]
    public async Task<ActionResult<CommentDto>> AddComment(Guid id, [FromBody] CreateCommentRequest request)
    {
        var userId = User.GetUserIdOrNull();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var videoExists = await _db.Videos.AnyAsync(v => v.Id == id);
        if (!videoExists)
        {
            return NotFound(new { message = "Video not found." });
        }

        var user = await _db.Users.FindAsync(userId.Value);
        if (user is null)
        {
            return Unauthorized();
        }

        var comment = new Comment
        {
            VideoId = id,
            UserId = user.Id,
            User = user,
            Content = request.Content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetComments), new { id }, comment.ToDto());
    }

    [Authorize]
    [HttpDelete("{id:guid}/comments/{commentId:guid}")]
    public async Task<IActionResult> DeleteComment(Guid id, Guid commentId)
    {
        var userId = User.GetUserIdOrNull();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var comment = await _db.Comments
            .FirstOrDefaultAsync(c => c.Id == commentId && c.VideoId == id);

        if (comment is null)
        {
            return NotFound();
        }

        if (comment.UserId != userId.Value)
        {
            return Forbid();
        }

        _db.Comments.Remove(comment);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
