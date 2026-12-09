using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;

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
}
