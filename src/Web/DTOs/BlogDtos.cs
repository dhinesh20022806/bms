using System.ComponentModel.DataAnnotations;

namespace Web.DTOs;

public class CreateBlogRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Slug { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    public string? ThumbnailUrl { get; set; }

    public bool IsPublished { get; set; } = false;
}

public class UpdateBlogRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Slug { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    public string? ThumbnailUrl { get; set; }

    public bool IsPublished { get; set; } = false;
}

public class TogglePublishRequest
{
    public bool IsPublished { get; set; }
}

public class BlogResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class ImageUploadResponse
{
    public int Success { get; set; }
    public ImageUploadFile? File { get; set; }
}

public class ImageUploadFile
{
    public string Url { get; set; } = string.Empty;
}
