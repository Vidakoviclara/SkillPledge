using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SkillPledge.Models;

namespace SkillPledge.ViewModels;

public class ProjectFormViewModel
{
    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateOnly? Deadline { get; set; }

    public List<int> SelectedSkillIds { get; set; } = [];

    [ValidateNever]
    public List<Skill> AvailableSkills { get; set; } = [];
}