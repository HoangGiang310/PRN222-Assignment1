using FUNewsManagement.Data.Entities;

namespace StudentNameMVC.Models;

public class ReportViewModel
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public List<NewsArticle> Items { get; set; } = new();
}

