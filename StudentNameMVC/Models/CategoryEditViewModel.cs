using FUNewsManagement.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace StudentNameMVC.Models;

public class CategoryEditViewModel
{
    public short CategoryId { get; set; }

    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = "";

    [Required]
    [StringLength(250)]
    public string CategoryDesciption { get; set; } = "";

    public short? ParentCategoryId { get; set; }

    public bool? IsActive { get; set; } = true;

    public static CategoryEditViewModel FromEntity(Category c) => new()
    {
        CategoryId = c.CategoryId,
        CategoryName = c.CategoryName,
        CategoryDesciption = c.CategoryDesciption,
        ParentCategoryId = c.ParentCategoryId,
        IsActive = c.IsActive
    };

    public Category ToEntity() => new()
    {
        CategoryId = CategoryId,
        CategoryName = CategoryName,
        CategoryDesciption = CategoryDesciption,
        ParentCategoryId = ParentCategoryId,
        IsActive = IsActive
    };
}

