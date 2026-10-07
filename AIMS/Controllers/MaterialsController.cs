using System.Security.Cryptography;
using AIMS.Models;
using AIMS.Utilities;
using AIMS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Controllers;

public class MaterialsController(AIMSContext context, CurrentUser currentUser, Configurations config, IWebHostEnvironment environment) : Controller
{
    private readonly AIMSContext _context = context;
    private readonly CurrentUser _currentUser = currentUser;
    private readonly Configurations _config = config;
    private readonly IWebHostEnvironment _environment = environment;

    private int InstructorId => _currentUser.GetUserId();

    private IQueryable<InstructorAllocation> MyAllocationsQuery()
    {
        var query = _context.InstructorAllocations
            .Include(a => a.Subject)
            .Include(a => a.Batch).ThenInclude(b => b.GradeLevel)
            .Include(a => a.Batch).ThenInclude(b => b.AcademicYear)
            .Include(a => a.Section)
            .Include(a => a.Semester)
            .Where(a => a.UserId == InstructorId && !a.IsDeleted && a.IsActive);

        int batchId = HttpContext.Session.GetInt32("BatchId") ?? 0;
        int sectionId = HttpContext.Session.GetInt32("SectionId") ?? 0;
        if (batchId > 0) query = query.Where(a => a.BatchId == batchId);
        if (sectionId > 0) query = query.Where(a => a.SectionId == sectionId);

        return query;
    }

    public async Task<IActionResult> Index(int? allocationId, int? subjectId)
    {
        var allocations = await MyAllocationsQuery().OrderBy(a => a.Subject.Name).ToListAsync();
        if (!allocations.Any())
        {
            TempData["Info"] = "No active course allocations found. Materials can only be shared for your allocated subjects.";
        }

        var subjectIds = allocations.Select(a => a.SubjectId).Distinct().ToList();

        var materialsQuery = _context.Materials
            .Include(m => m.MaterialType)
            .Include(m => m.MaterialsFiles.Where(f => !f.IsDeleted))
                .ThenInclude(f => f.FileType)
            .Where(m => m.UserId == InstructorId && !m.IsDeleted);

        if (subjectId.HasValue && subjectId > 0)
            materialsQuery = materialsQuery.Where(m => m.SubjectId == subjectId);
        else if (subjectIds.Any())
            materialsQuery = materialsQuery.Where(m => subjectIds.Contains(m.SubjectId));

        if (allocationId.HasValue && allocationId > 0)
        {
            var allocation = allocations.FirstOrDefault(a => a.Id == allocationId);
            if (allocation != null)
                materialsQuery = materialsQuery.Where(m => m.SubjectId == allocation.SubjectId);
        }

        var materials = await materialsQuery
            .OrderByDescending(m => m.CreatedDate)
            .ToListAsync();

        ViewBag.Allocations = allocations;
        ViewBag.AllocationId = allocationId;
        ViewBag.SubjectId = subjectId;
        ViewBag.Subjects = allocations
            .GroupBy(a => a.SubjectId)
            .Select(g => g.First().Subject)
            .OrderBy(s => s.Name)
            .ToList();

        _config.changeMenuType((int)menuTypes.General);
        return View(materials);
    }

    public async Task<IActionResult> Create(int? allocationId)
    {
        var allocations = await MyAllocationsQuery().OrderBy(a => a.Subject.Name).ToListAsync();
        if (!allocations.Any())
        {
            TempData["Error"] = "You have no active allocations to share materials for.";
            return RedirectToAction(nameof(Index));
        }

        var model = new MaterialFormViewModel
        {
            AllocationId = allocationId ?? allocations.First().Id,
            Allocations = BuildAllocationSelectList(allocations, allocationId),
            MaterialTypes = await BuildMaterialTypeSelectListAsync()
        };

        var selected = allocations.FirstOrDefault(a => a.Id == model.AllocationId) ?? allocations.First();
        model.SubjectId = selected.SubjectId;

        _config.changeMenuType((int)menuTypes.General);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(524288000)] // 500 MB limit
    [RequestFormLimits(MultipartBodyLengthLimit = 524288000)]
    public async Task<IActionResult> Create(MaterialFormViewModel model)
    {
        var allocations = await MyAllocationsQuery().ToListAsync();
        var allocation = allocations.FirstOrDefault(a => a.Id == model.AllocationId);

        if (allocation == null)
            ModelState.AddModelError(nameof(model.AllocationId), "Invalid course allocation selected.");

        if (model.UploadFile == null || model.UploadFile.Length == 0)
        {
            ModelState.AddModelError(nameof(model.UploadFile), "Please select a file to upload.");
        }
        else
        {
            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".jpg", ".jpeg", ".png", ".txt", ".mp4", ".zip", ".rar" };
            var extension = System.IO.Path.GetExtension(model.UploadFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(nameof(model.UploadFile), $"The file type '{extension}' is not allowed. Allowed types are: PDF, Word, Excel, PowerPoint, Text, Images, Video, and Archives.");
            }
        }

        if (!ModelState.IsValid)
        {
            model.Allocations = BuildAllocationSelectList(allocations, model.AllocationId);
            model.MaterialTypes = await BuildMaterialTypeSelectListAsync(model.MaterialTypeId);
            if (allocation != null) model.SubjectId = allocation.SubjectId;
            return View(model);
        }

        var material = new Material
        {
            Title = model.Title.Trim(),
            Description = model.Description?.Trim(),
            SubjectId = allocation!.SubjectId,
            MaterialTypeId = model.MaterialTypeId,
            UserId = InstructorId,
            CreatedDate = DateTime.Now,
            IsActive = true,
            IsDeleted = false
        };

        _context.Materials.Add(material);
        await _context.SaveChangesAsync();

        await SaveMaterialFileAsync(material.Id, model.UploadFile, _currentUser.GetActionBy());

        TempData["Success"] = "Material uploaded and shared successfully.";
        return RedirectToAction(nameof(Index), new { allocationId = model.AllocationId });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var material = await _context.Materials
            .Include(m => m.MaterialsFiles.Where(f => !f.IsDeleted))
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == InstructorId && !m.IsDeleted);

        if (material == null)
        {
            TempData["Error"] = "Material not found or you do not have permission to edit it.";
            return RedirectToAction(nameof(Index));
        }

        var allocations = await MyAllocationsQuery()
            .Where(a => a.SubjectId == material.SubjectId)
            .ToListAsync();

        var file = material.MaterialsFiles.FirstOrDefault();
        var model = new MaterialFormViewModel
        {
            Id = material.Id,
            Title = material.Title,
            Description = material.Description,
            SubjectId = material.SubjectId,
            MaterialTypeId = material.MaterialTypeId,
            AllocationId = allocations.FirstOrDefault()?.Id ?? 0,
            ExistingFileName = file?.Name,
            ExistingFileUrl = file?.Url,
            ExistingFileSize = file?.Size ?? 0,
            Allocations = BuildAllocationSelectList(allocations, allocations.FirstOrDefault()?.Id),
            MaterialTypes = await BuildMaterialTypeSelectListAsync(material.MaterialTypeId)
        };

        _config.changeMenuType((int)menuTypes.General);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(524288000)] // 500 MB limit
    [RequestFormLimits(MultipartBodyLengthLimit = 524288000)]
    public async Task<IActionResult> Edit(int id, MaterialFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        var material = await _context.Materials
            .Include(m => m.MaterialsFiles.Where(f => !f.IsDeleted))
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == InstructorId && !m.IsDeleted);

        if (material == null)
        {
            TempData["Error"] = "Material not found or you do not have permission to edit it.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            var allocations = await MyAllocationsQuery().Where(a => a.SubjectId == material.SubjectId).ToListAsync();
            model.Allocations = BuildAllocationSelectList(allocations, model.AllocationId);
            model.MaterialTypes = await BuildMaterialTypeSelectListAsync(model.MaterialTypeId);
            var file = material.MaterialsFiles.FirstOrDefault();
            model.ExistingFileName = file?.Name;
            model.ExistingFileUrl = file?.Url;
            model.ExistingFileSize = file?.Size ?? 0;
            return View(model);
        }

        material.Title = model.Title.Trim();
        material.Description = model.Description?.Trim();
        material.MaterialTypeId = model.MaterialTypeId;

        if (model.UploadFile != null && model.UploadFile.Length > 0)
        {
            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".jpg", ".jpeg", ".png", ".txt", ".mp4", ".zip", ".rar" };
            var extension = System.IO.Path.GetExtension(model.UploadFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(nameof(model.UploadFile), $"The file type '{extension}' is not allowed. Allowed types are: PDF, Word, Excel, PowerPoint, Text, Images, Video, and Archives.");
                
                var allocations = await MyAllocationsQuery().Where(a => a.SubjectId == material.SubjectId).ToListAsync();
                model.Allocations = BuildAllocationSelectList(allocations, model.AllocationId);
                model.MaterialTypes = await BuildMaterialTypeSelectListAsync(model.MaterialTypeId);
                var file = material.MaterialsFiles.FirstOrDefault();
                model.ExistingFileName = file?.Name;
                model.ExistingFileUrl = file?.Url;
                model.ExistingFileSize = file?.Size ?? 0;
                return View(model);
            }

            foreach (var oldFile in material.MaterialsFiles.Where(f => !f.IsDeleted))
            {
                oldFile.IsDeleted = true;
                oldFile.IsActive = false;
                DeletePhysicalFile(oldFile.Url);
            }

            await SaveMaterialFileAsync(material.Id, model.UploadFile, _currentUser.GetActionBy());
        }

        _context.Update(material);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Material updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var material = await _context.Materials
            .Include(m => m.MaterialsFiles)
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == InstructorId && !m.IsDeleted);

        if (material == null)
            return Json(new { success = false, message = "Material not found." });

        material.IsDeleted = true;
        material.IsActive = false;

        foreach (var file in material.MaterialsFiles.Where(f => !f.IsDeleted))
        {
            file.IsDeleted = true;
            file.IsActive = false;
        }

        await _context.SaveChangesAsync();
        return Json(new { success = true, message = "Material removed successfully." });
    }

    public async Task<IActionResult> Download(int id)
    {
        var file = await _context.MaterialsFiles
            .Include(f => f.Material)
            .FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted && f.Material != null && !f.Material.IsDeleted);

        if (file == null || file.Material.UserId != InstructorId)
            return NotFound();

        return ServeFile(file);
    }

    private async Task SaveMaterialFileAsync(int materialId, IFormFile uploadFile, int createdBy)
    {
        string extension = Path.GetExtension(uploadFile.FileName).ToLowerInvariant();
        string safeName = Path.GetFileName(uploadFile.FileName);
        string storedName = $"{Guid.NewGuid():N}{extension}";
        string relativeFolder = Path.Combine("uploads", "materials", materialId.ToString());
        string absoluteFolder = Path.Combine(_environment.WebRootPath, relativeFolder);
        Directory.CreateDirectory(absoluteFolder);

        string absolutePath = Path.Combine(absoluteFolder, storedName);
        await using (var stream = new FileStream(absolutePath, FileMode.Create))
        {
            await uploadFile.CopyToAsync(stream);
        }

        string hash;
        await using (var readStream = uploadFile.OpenReadStream())
        {
            readStream.Position = 0;
            hash = BitConverter.ToString(SHA256.HashData(readStream)).Replace("-", "").ToLowerInvariant();
        }

        var materialsFile = new MaterialsFile
        {
            MaterialId = materialId,
            Name = safeName,
            Url = "/" + relativeFolder.Replace("\\", "/") + "/" + storedName,
            FileTypeId = await ResolveFileTypeIdAsync(extension),
            Size = uploadFile.Length,
            FileHash = hash,
            CreatedDate = DateTime.Now,
            CreatedBy = createdBy,
            IsActive = true,
            IsDeleted = false
        };

        _context.MaterialsFiles.Add(materialsFile);
        await _context.SaveChangesAsync();
    }

    private async Task<int> ResolveFileTypeIdAsync(string extension)
    {
        extension = extension.TrimStart('.').ToLowerInvariant();
        var types = await _context.FileTypes.Where(x => !x.IsDeleted && x.IsActive).ToListAsync();

        var match = types.FirstOrDefault(t =>
            t.Name.Equals(extension, StringComparison.OrdinalIgnoreCase) ||
            t.Name.Contains(extension, StringComparison.OrdinalIgnoreCase));

        if (match != null) return match.Id;

        var extensionMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["pdf"] = "PDF",
            ["doc"] = "Word",
            ["docx"] = "Word",
            ["ppt"] = "PowerPoint",
            ["pptx"] = "PowerPoint",
            ["xls"] = "Excel",
            ["xlsx"] = "Excel",
            ["jpg"] = "Image",
            ["jpeg"] = "Image",
            ["png"] = "Image",
            ["mp4"] = "Video",
            ["zip"] = "Archive"
        };

        if (extensionMap.TryGetValue(extension, out var typeName))
        {
            match = types.FirstOrDefault(t => t.Name.Contains(typeName, StringComparison.OrdinalIgnoreCase));
            if (match != null) return match.Id;
        }

        // Self-healing: if no file type exists, create it on the fly
        string newTypeName = extensionMap.TryGetValue(extension, out var mappedName) ? mappedName : extension.ToUpper();
        if (string.IsNullOrWhiteSpace(newTypeName)) newTypeName = "Other";

        var newFileType = new FileType
        {
            Name = newTypeName,
            IsActive = true,
            IsDeleted = false
        };

        _context.FileTypes.Add(newFileType);
        await _context.SaveChangesAsync();

        return newFileType.Id;
    }

    private SelectList BuildAllocationSelectList(IEnumerable<InstructorAllocation> allocations, int? selectedId = null)
    {
        return new SelectList(
            allocations.Select(a => new
            {
                a.Id,
                Label = $"{a.Subject?.Name} — {a.Batch?.GradeLevel?.Name} / {a.Section?.Section} ({a.Semester?.Name})"
            }),
            "Id", "Label", selectedId);
    }

    private async Task<SelectList> BuildMaterialTypeSelectListAsync(int? selectedId = null)
    {
        var types = await _context.MaterialTypes
            .Where(x => !x.IsDeleted && x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();

        return new SelectList(types, "Id", "Name", selectedId);
    }

    private void DeletePhysicalFile(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;
        string relative = url.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
        string path = Path.Combine(_environment.WebRootPath, relative);
        if (System.IO.File.Exists(path))
            System.IO.File.Delete(path);
    }

    private IActionResult ServeFile(MaterialsFile file)
    {
        string relative = file.Url.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
        string path = Path.Combine(_environment.WebRootPath, relative);
        if (!System.IO.File.Exists(path))
            return NotFound();

        string contentType = "application/octet-stream";
        return PhysicalFile(path, contentType, file.Name);
    }
}
