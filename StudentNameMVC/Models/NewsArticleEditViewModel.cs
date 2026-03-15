using FUNewsManagement.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace StudentNameMVC.Models;

public class NewsArticleEditViewModel
{
    [Required]
    [StringLength(20)]
    public string NewsArticleId { get; set; } = "";

    [StringLength(400)]
    public string? NewsTitle { get; set; }

    [Required]
    [StringLength(150)]
    public string Headline { get; set; } = "";

    [StringLength(4000)]
    public string? NewsContent { get; set; }

    [StringLength(400)]
    public string? NewsSource { get; set; }

    public short? CategoryId { get; set; }

    public bool? NewsStatus { get; set; } = true;

    public List<int> SelectedTagIds { get; set; } = new();

    public static NewsArticleEditViewModel FromEntity(NewsArticle a) => new()
    {
        NewsArticleId = a.NewsArticleId,
        NewsTitle = a.NewsTitle,
        Headline = a.Headline,
        NewsContent = a.NewsContent,
        NewsSource = a.NewsSource,
        CategoryId = a.CategoryId,
        NewsStatus = a.NewsStatus,
        SelectedTagIds = a.NewsTags.Select(nt => nt.TagId).ToList()
    };
}

