using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagement.Data.Entities;

[Table("NewsTag")]
public class NewsTag
{
    public string NewsArticleId { get; set; } = null!;

    public int TagId { get; set; }

    public NewsArticle NewsArticle { get; set; } = null!;

    public Tag Tag { get; set; } = null!;
}

