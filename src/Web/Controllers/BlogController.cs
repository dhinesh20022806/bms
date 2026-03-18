using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web.Data;
using Web.DTOs;
using Web.Models;

namespace Web.Controllers;

[ApiController]
[Route("api/blogs")]
[Authorize]
public class BlogController : ControllerBase
{
    private const string DefaultThumbnail = "/images/default-thumbnail.svg";
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public BlogController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException());

    [AllowAnonymous]
    [HttpGet("all/{slug}")]
    public async Task<IActionResult> GetPublicBlog(string slug)
    {
        var blog = await _db.Blogs
            .Include(b => b.Author)
            .Where(b => b.Slug == slug && b.IsPublished)
            .Select(b => new BlogResponse
            {
                Id = b.Id,
                Title = b.Title,
                Slug = b.Slug,
                Content = b.Content,
                AuthorName = b.Author.Username,
                ThumbnailUrl = b.ThumbnailUrl ?? DefaultThumbnail,
                IsPublished = b.IsPublished,
                CreatedAt = b.CreatedAt,
                UpdatedAt = b.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (blog == null)
            return NotFound(new { error = "Blog not found" });

        return Ok(blog);
    }

    [AllowAnonymous]
    [HttpGet("all")]
    public async Task<IActionResult> GetAllBlogs()
    {
        var blogs = await _db.Blogs
            .Include(b => b.Author)
            .Where(b => b.IsPublished)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BlogResponse
            {
                Id = b.Id,
                Title = b.Title,
                Slug = b.Slug,
                Content = b.Content,
                AuthorName = b.Author.Username,
                ThumbnailUrl = b.ThumbnailUrl ?? DefaultThumbnail,
                IsPublished = b.IsPublished,
                CreatedAt = b.CreatedAt,
                UpdatedAt = b.UpdatedAt
            })
            .ToListAsync();

        return Ok(blogs);
    }

    [HttpGet]
    public async Task<IActionResult> GetMyBlogs()
    {
        var userId = GetUserId();
        var blogs = await _db.Blogs
            .Where(b => b.AuthorId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BlogResponse
            {
                Id = b.Id,
                Title = b.Title,
                Slug = b.Slug,
                Content = b.Content,
                ThumbnailUrl = b.ThumbnailUrl ?? DefaultThumbnail,
                IsPublished = b.IsPublished,
                CreatedAt = b.CreatedAt,
                UpdatedAt = b.UpdatedAt
            })
            .ToListAsync();

        return Ok(blogs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBlog(int id)
    {
        var userId = GetUserId();
        var blog = await _db.Blogs
            .Where(b => b.Id == id && b.AuthorId == userId)
            .Select(b => new BlogResponse
            {
                Id = b.Id,
                Title = b.Title,
                Slug = b.Slug,
                Content = b.Content,
                ThumbnailUrl = b.ThumbnailUrl ?? DefaultThumbnail,
                IsPublished = b.IsPublished,
                CreatedAt = b.CreatedAt,
                UpdatedAt = b.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (blog == null)
            return NotFound(new { error = "Blog not found" });

        return Ok(blog);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBlogRequest request)
    {
        var userId = GetUserId();
        var slug = string.IsNullOrWhiteSpace(request.Slug)
            ? GenerateSlug(request.Title)
            : GenerateSlug(request.Slug);

        // Ensure unique slug
        var baseSlug = slug;
        var counter = 1;
        while (await _db.Blogs.AnyAsync(b => b.Slug == slug))
        {
            slug = $"{baseSlug}-{counter++}";
        }

        var blog = new Blog
        {
            AuthorId = userId,
            Title = request.Title,
            Slug = slug,
            Content = request.Content,
            ThumbnailUrl = string.IsNullOrWhiteSpace(request.ThumbnailUrl) ? null : request.ThumbnailUrl,
            IsPublished = request.IsPublished
        };

        _db.Blogs.Add(blog);
        await _db.SaveChangesAsync();

        return StatusCode(201, new BlogResponse
        {
            Id = blog.Id,
            Title = blog.Title,
            Slug = blog.Slug,
            Content = blog.Content,
            ThumbnailUrl = blog.ThumbnailUrl ?? DefaultThumbnail,
            IsPublished = blog.IsPublished,
            CreatedAt = blog.CreatedAt,
            UpdatedAt = blog.UpdatedAt
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBlogRequest request)
    {
        var userId = GetUserId();
        var blog = await _db.Blogs.FirstOrDefaultAsync(b => b.Id == id && b.AuthorId == userId);

        if (blog == null)
            return NotFound(new { error = "Blog not found" });

        blog.Title = request.Title;
        blog.Content = request.Content;
        blog.ThumbnailUrl = string.IsNullOrWhiteSpace(request.ThumbnailUrl) ? null : request.ThumbnailUrl;
        blog.IsPublished = request.IsPublished;
        blog.UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(request.Slug))
        {
            var newSlug = GenerateSlug(request.Slug);
            if (newSlug != blog.Slug)
            {
                var baseSlug = newSlug;
                var counter = 1;
                while (await _db.Blogs.AnyAsync(b => b.Slug == newSlug && b.Id != id))
                {
                    newSlug = $"{baseSlug}-{counter++}";
                }
                blog.Slug = newSlug;
            }
        }

        await _db.SaveChangesAsync();

        return Ok(new BlogResponse
        {
            Id = blog.Id,
            Title = blog.Title,
            Slug = blog.Slug,
            Content = blog.Content,
            ThumbnailUrl = blog.ThumbnailUrl ?? DefaultThumbnail,
            IsPublished = blog.IsPublished,
            CreatedAt = blog.CreatedAt,
            UpdatedAt = blog.UpdatedAt
        });
    }

    [HttpPatch("{id}/publish")]
    public async Task<IActionResult> TogglePublish(int id, [FromBody] TogglePublishRequest request)
    {
        var userId = GetUserId();
        var blog = await _db.Blogs.FirstOrDefaultAsync(b => b.Id == id && b.AuthorId == userId);

        if (blog == null)
            return NotFound(new { error = "Blog not found" });

        blog.IsPublished = request.IsPublished;
        blog.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(new BlogResponse
        {
            Id = blog.Id,
            Title = blog.Title,
            Slug = blog.Slug,
            Content = blog.Content,
            ThumbnailUrl = blog.ThumbnailUrl ?? DefaultThumbnail,
            IsPublished = blog.IsPublished,
            CreatedAt = blog.CreatedAt,
            UpdatedAt = blog.UpdatedAt
        });
    }

    [HttpPost("upload-image")]
    public async Task<IActionResult> UploadImage(IFormFile image)
    {
        if (image == null || image.Length == 0)
            return BadRequest(new ImageUploadResponse { Success = 0 });

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
        if (!allowedTypes.Contains(image.ContentType))
            return BadRequest(new ImageUploadResponse { Success = 0 });

        if (image.Length > 5 * 1024 * 1024) // 5MB limit
            return BadRequest(new ImageUploadResponse { Success = 0 });

        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
        var filePath = Path.Combine(uploadsDir, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await image.CopyToAsync(stream);
        }

        return Ok(new ImageUploadResponse
        {
            Success = 1,
            File = new ImageUploadFile { Url = $"/uploads/{fileName}" }
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var blog = await _db.Blogs.FirstOrDefaultAsync(b => b.Id == id && b.AuthorId == userId);

        if (blog == null)
            return NotFound(new { error = "Blog not found" });

        _db.Blogs.Remove(blog);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static string GenerateSlug(string title)
    {
        return System.Text.RegularExpressions.Regex
            .Replace(title.ToLowerInvariant(), @"[^a-z0-9]+", "-")
            .Trim('-');
    }
}
