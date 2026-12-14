using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VideoShare.Api.Models;

namespace VideoShare.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher<User> passwordHasher)
    {
        if (await db.Users.AnyAsync())
        {
            return;
        }

        var alex = new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Username = "alex_studio",
            Email = "alex@videoshare.dev",
            AvatarUrl = "https://api.dicebear.com/9.x/avataaars/svg?seed=alex_studio",
            Bio = "Filmmaker & motion designer exploring 4K nature and open-source animation.",
            CreatedAt = DateTime.UtcNow.AddDays(-14)
        };
        alex.PasswordHash = passwordHasher.HashPassword(alex, "Demo@1234");

        var maya = new User
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Username = "maya_films",
            Email = "maya@videoshare.dev",
            AvatarUrl = "https://api.dicebear.com/9.x/avataaars/svg?seed=maya_films",
            Bio = "Creative coder, sci-fi shorts, and camera gear breakdowns.",
            CreatedAt = DateTime.UtcNow.AddDays(-10)
        };
        maya.PasswordHash = passwordHasher.HashPassword(maya, "Demo@1234");

        db.Users.AddRange(alex, maya);

        var videos = new List<Video>
        {
            new()
            {
                Id = Guid.Parse("aaaaaaaa-1111-1111-1111-111111111111"),
                Title = "Big Buck Bunny — Open Animation Short",
                Description = "A classic Blender Institute open movie showcasing expressive character animation, lush forest lighting, and crisp sound design.",
                CloudinaryPublicId = "samples/big_buck_bunny",
                VideoUrl = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4",
                ThumbnailUrl = "http://localhost:5011/thumbnails/big-buck-bunny.svg",
                DurationSeconds = 596,
                ViewsCount = 14820,
                Tags = "animation,blender,short-film",
                UserId = alex.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            },
            new()
            {
                Id = Guid.Parse("bbbbbbbb-2222-2222-2222-222222222222"),
                Title = "Tears of Steel — Sci-Fi VFX Showcase",
                Description = "Live-action compositing meets Blender VFX in a cyberpunk Amsterdam short film.",
                CloudinaryPublicId = "samples/tears_of_steel",
                VideoUrl = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/TearsOfSteel.mp4",
                ThumbnailUrl = "http://localhost:5011/thumbnails/tears-of-steel.svg",
                DurationSeconds = 734,
                ViewsCount = 9340,
                Tags = "sci-fi,vfx,cinema",
                UserId = maya.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new()
            {
                Id = Guid.Parse("cccccccc-3333-3333-3333-333333333333"),
                Title = "Sintel — Fantasy Short Film",
                Description = "A lone wanderer searches for a baby dragon in this atmospheric fantasy adventure.",
                CloudinaryPublicId = "samples/sintel",
                VideoUrl = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/Sintel.mp4",
                ThumbnailUrl = "http://localhost:5011/thumbnails/sintel.svg",
                DurationSeconds = 888,
                ViewsCount = 21450,
                Tags = "fantasy,animation,storytelling",
                UserId = alex.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new()
            {
                Id = Guid.Parse("dddddddd-4444-4444-4444-444444444444"),
                Title = "For Bigger Blazes — Cinematic Color Grade Reel",
                Description = "Quick fire-lit lighting study testing dynamic range and rich shadows in 1080p.",
                CloudinaryPublicId = "samples/for_bigger_blazes",
                VideoUrl = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4",
                ThumbnailUrl = "http://localhost:5011/thumbnails/for-bigger-blazes.svg",
                DurationSeconds = 15,
                ViewsCount = 4120,
                Tags = "cinematography,color-grade,reel",
                UserId = maya.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            }
        };

        db.Videos.AddRange(videos);

        db.VideoLikes.AddRange(
            new VideoLike { VideoId = videos[0].Id, UserId = maya.Id, CreatedAt = DateTime.UtcNow.AddDays(-6) },
            new VideoLike { VideoId = videos[1].Id, UserId = alex.Id, CreatedAt = DateTime.UtcNow.AddDays(-4) },
            new VideoLike { VideoId = videos[2].Id, UserId = maya.Id, CreatedAt = DateTime.UtcNow.AddDays(-2) }
        );

        db.Comments.AddRange(
            new Comment
            {
                VideoId = videos[0].Id,
                UserId = maya.Id,
                Content = "The lighting through the forest canopy still looks incredible after all these years!",
                CreatedAt = DateTime.UtcNow.AddDays(-6)
            },
            new Comment
            {
                VideoId = videos[1].Id,
                UserId = alex.Id,
                Content = "Love the motion tracking and compositing breakdown on the bridge scene.",
                CreatedAt = DateTime.UtcNow.AddDays(-4)
            },
            new Comment
            {
                VideoId = videos[2].Id,
                UserId = maya.Id,
                Content = "The score and pacing in the final act never fail to hit hard.",
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            }
        );

        await db.SaveChangesAsync();
    }
}
