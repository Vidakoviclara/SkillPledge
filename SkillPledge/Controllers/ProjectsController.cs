using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

public class ProjectsController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var projects = await context.Projects
            .AsNoTracking()
            .Include(project => project.SkillsNeeded)
            .OrderByDescending(project => project.CreatedAt)
            .ToListAsync();

        return View(projects);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await context.Projects
            .AsNoTracking()
            .Include(project => project.Owner)
            .Include(project => project.SkillsNeeded)
            .Include(project => project.Pledges)
                .ThenInclude(pledge => pledge.User)
            .Include(project => project.Pledges)
                .ThenInclude(pledge => pledge.Skill)
            .FirstOrDefaultAsync(project => project.Id == id);

        return project is null ? NotFound() : View(project);
    }

    [Authorize]
    public async Task<IActionResult> Create()
    {
        var model = new ProjectFormViewModel
        {
            AvailableSkills = await LoadSkillsAsync()
        };

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectFormViewModel model)
    {
        if (model.Deadline is not null && model.Deadline.Value <= DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(nameof(model.Deadline), "The deadline must be in the future.");
        }

        var selectedIds = model.SelectedSkillIds.Distinct().ToList();
        if (selectedIds.Count == 0)
        {
            ModelState.AddModelError(nameof(model.SelectedSkillIds), "Select at least one skill.");
        }

        var skills = await context.Skills
            .Where(skill => selectedIds.Contains(skill.Id))
            .ToListAsync();

        if (skills.Count != selectedIds.Count)
        {
            ModelState.AddModelError(nameof(model.SelectedSkillIds), "One or more selected skills do not exist.");
        }

        if (!ModelState.IsValid)
        {
            model.AvailableSkills = await LoadSkillsAsync();
            return View(model);
        }

        var project = new Project
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            Deadline = model.Deadline!.Value,
            OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            SkillsNeeded = skills
        };

        context.Projects.Add(project);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = project.Id });
    }

    private Task<List<Skill>> LoadSkillsAsync() =>
        context.Skills.AsNoTracking().OrderBy(skill => skill.Name).ToListAsync();
}