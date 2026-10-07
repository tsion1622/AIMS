using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AIMS.ViewModels;

public class MaterialFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200)]
    [Display(Name = "Title")]
    public string Title { get; set; }

    [Display(Name = "Description")]
    public string Description { get; set; }

    [Required(ErrorMessage = "Please select a course allocation")]
    [Display(Name = "Course / Allocation")]
    public int AllocationId { get; set; }

    [Display(Name = "Subject")]
    public int SubjectId { get; set; }

    [Required(ErrorMessage = "Material type is required")]
    [Display(Name = "Material Type")]
    public int MaterialTypeId { get; set; }

    [Display(Name = "Upload File")]
    public IFormFile UploadFile { get; set; }

    public string ExistingFileName { get; set; }
    public string ExistingFileUrl { get; set; }
    public long ExistingFileSize { get; set; }

    public SelectList Allocations { get; set; }
    public SelectList MaterialTypes { get; set; }
}
