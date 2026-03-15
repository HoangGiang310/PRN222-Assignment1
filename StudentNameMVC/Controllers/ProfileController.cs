using System.Security.Claims;
using FUNewsManagement.Data.Entities;
using FUNewsManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentNameMVC.Models;

namespace StudentNameMVC.Controllers;

[Authorize(Roles = "Staff")]
public class ProfileController : Controller
{
    private readonly ISystemAccountService _accounts;

    public ProfileController(ISystemAccountService accounts)
    {
        _accounts = accounts;
    }

    public async Task<IActionResult> Index()
    {
        var id = short.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var entity = await _accounts.GetByIdAsync(id);
        if (entity is null) return NotFound();
        return View(ProfileEditViewModel.FromEntity(entity));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileEditViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var id = short.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (model.AccountId != id) return Forbid();

        var entity = await _accounts.GetByIdAsync(id);
        if (entity is null) return NotFound();

        entity.AccountName = model.AccountName;
        entity.AccountEmail = model.AccountEmail;
        entity.AccountPassword = model.AccountPassword;

        await _accounts.UpdateAsync(entity);
        TempData["Ok"] = "Profile updated.";
        return RedirectToAction(nameof(Index));
    }
}

