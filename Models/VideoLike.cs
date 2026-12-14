namespace VideoShare.Api.Models;

public class VideoLike
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Guid VideoId { get; set; }
    public Video Video { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}
