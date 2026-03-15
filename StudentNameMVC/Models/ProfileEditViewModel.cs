using FUNewsManagement.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace StudentNameMVC.Models;

public class ProfileEditViewModel
{
    public short AccountId { get; set; }

    [StringLength(100)]
    public string? AccountName { get; set; }

    [EmailAddress]
    [StringLength(70)]
    public string? AccountEmail { get; set; }

    [StringLength(70)]
    [DataType(DataType.Password)]
    public string? AccountPassword { get; set; }

    public static ProfileEditViewModel FromEntity(SystemAccount a) => new()
    {
        AccountId = a.AccountId,
        AccountName = a.AccountName,
        AccountEmail = a.AccountEmail,
        AccountPassword = a.AccountPassword
    };
}

