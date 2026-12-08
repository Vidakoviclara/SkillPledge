using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;
using System.Security.Cryptography;

namespace SkillPledge.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager)
    {
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync()
            || await context.Projects.AnyAsync()
            || await context.Skills.AnyAsync()
            || await context.Pledges.AnyAsync())
        {
            return;
        }

        await using var transaction = await context.Database.BeginTransactionAsync();

        var password = CreateDevelopmentPassword();
        var students = new[]
        {
            new DemoStudent("student.one@skillpledge.local"),
            new DemoStudent("student.two@skillpledge.local")
        };
        var users = new List<IdentityUser>();

        foreach (var student in students)
        {
            var user = new IdentityUser
            {
                UserName = student.Email,
                Email = student.Email,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Could not create demo user '{student.Email}': {errors}");
            }

            users.Add(user);
        }

        var skills = new[]
        {
            "Marketing",
            "Business plan",
            "Graphic design",
            "UX design",
            "Web development",
            "Mobile development",
            "Data analysis",
            "Financial planning",
            "Legal advice",
            "Social media",
            "Photography & video",
            "Copywriting"
        }.Select(name => new Skill { Name = name }).ToList();
        await context.Skills.AddRangeAsync(skills);

        Skill FindSkill(string name) => skills.Single(skill => skill.Name == name);

        var projects = new[]
        {
            new Project
            {
                Title = "Greener Roofs for the Student Union",
                Description = "Design a small rooftop garden that cools the student union, supports pollinators, and gives environmental science students a living research site.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(90)),
                Status = ProjectStatus.Open,
                OwnerId = users[0].Id,
                SkillsNeeded = [FindSkill("Graphic design"), FindSkill("Data analysis"), FindSkill("Photography & video")]
            },
            new Project
            {
                Title = "Accessible Campus Wayfinding Map",
                Description = "Build a mobile-friendly map of step-free routes, lifts, quiet spaces, and accessible entrances, verified with students and campus services.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(75)),
                Status = ProjectStatus.InProgress,
                OwnerId = users[1].Id,
                SkillsNeeded = [FindSkill("UX design"), FindSkill("Web development"), FindSkill("Mobile development")]
            },
            new Project
            {
                Title = "Student Food Cooperative",
                Description = "Create a practical plan for a student-run cooperative that makes affordable local produce available on campus throughout the term.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(120)),
                Status = ProjectStatus.Open,
                OwnerId = users[0].Id,
                SkillsNeeded = [FindSkill("Business plan"), FindSkill("Financial planning"), FindSkill("Legal advice"), FindSkill("Marketing")]
            },
            new Project
            {
                Title = "Voices of the Old Harbour",
                Description = "Record and publish short interviews with local residents about the harbour's working history, with clear consent and an accessible transcript archive.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(60)),
                Status = ProjectStatus.Completed,
                OwnerId = users[1].Id,
                SkillsNeeded = [FindSkill("Photography & video"), FindSkill("Copywriting"), FindSkill("Social media")]
            }
        };
        await context.Projects.AddRangeAsync(projects);
        await context.SaveChangesAsync();

        await context.Pledges.AddRangeAsync(
            new Pledge
            {
                ProjectId = projects[0].Id,
                UserId = users[1].Id,
                SkillId = FindSkill("Data analysis").Id,
                Hours = 8,
                Message = "I can help estimate the roof's growing capacity and track the temperature impact."
            },
            new Pledge
            {
                ProjectId = projects[1].Id,
                UserId = users[0].Id,
                SkillId = FindSkill("UX design").Id,
                Hours = 6,
                Message = "I can run a short accessibility-focused test of the route-finding screens."
            });

        await context.SaveChangesAsync();
        await transaction.CommitAsync();

        foreach (var student in students)
        {
            Console.WriteLine($"Development demo login: {student.Email} / {password}");
        }
    }

    private static string CreateDevelopmentPassword()
    {
        const string lowercase = "abcdefghijklmnopqrstuvwxyz";
        const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string digits = "0123456789";
        const string symbols = "!@$?_-";
        const string allCharacters = lowercase + uppercase + digits + symbols;
        var password = new char[24];

        password[0] = Pick(lowercase);
        password[1] = Pick(uppercase);
        password[2] = Pick(digits);
        password[3] = Pick(symbols);
        for (var index = 4; index < password.Length; index++)
        {
            password[index] = Pick(allCharacters);
        }

        for (var index = password.Length - 1; index > 0; index--)
        {
            var swapIndex = RandomNumberGenerator.GetInt32(index + 1);
            (password[index], password[swapIndex]) = (password[swapIndex], password[index]);
        }

        return new string(password);
    }

    private static char Pick(string characters) =>
        characters[RandomNumberGenerator.GetInt32(characters.Length)];

    private sealed record DemoStudent(string Email);
}
