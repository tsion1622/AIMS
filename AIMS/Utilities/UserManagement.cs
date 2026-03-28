using DocumentFormat.OpenXml.Spreadsheet;
using AIMS.Models;
using AIMS.ViewModels;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AIMS.Utilities;
public class UserManagement
{
    private readonly AIMSContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public UserManagement(AIMSContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    
    private void SetSessionInt32(string key, int value)
    {
        _httpContextAccessor.HttpContext.Session.SetInt32(key, value);
    }
    
    private void SetSessionString(string key, string value)
    {
        _httpContextAccessor.HttpContext.Session.SetString(key, value);
    }
    
    public void setUserInfo(User user)
    {
        var fullName =$"{user.Employee.FirstName} {user.Employee.FirstName}" ;
        SetSessionString("LastLogon", user.LastLogon.ToString());
        SetSessionInt32("UserId", user.EmployeeId);
        SetSessionString("FullName", fullName);
        SetSessionString("Employee", fullName);
        SetSessionString("AmharicFullName", fullName);
        SetSessionString("UserName", user.UserName);
        SetSessionInt32("ActionBy", user.Id);
        SetSessionInt32("LanguageId", 1);
    }

    public void setUserImage(User user)
    {
        string defaultUrl = user.Employee.SexId == (int)Gander.Male
            ? "~/Content/img/user/Male_No_Image.jpg" : "~/Content/img/user/Female_No_Image.jpg";
        SetSessionString("PhotoUrl", defaultUrl);
        if (!string.IsNullOrEmpty(user.Photo))
        {
            SetSessionString("PhotoUrl", user.Photo);
        }
    }

    public List<UserRoleViewModel> GetUserRoles(int userId)
    {
        var roles = _context.UserRoles
            .Include(x => x.Role)
            .Where(x => x.UserId == userId && x.IsActive)
            .ToList();

        if (!roles.Any())
        {
            SetSessionString("RoleName", "Role not set!");
            return new List<UserRoleViewModel>();
        }

        var userRoles = roles.Select(role => new UserRoleViewModel
        {
            Id = role.Id,
            RoleId = role.RoleId,
            RoleName = role.Role.Name,
            IsSuperAdministrator = role.Role.Name == "Super Administrator",
            UserId = role.UserId
        }).ToList();

        var superAdmin = userRoles.FirstOrDefault(x => x.IsSuperAdministrator);
        SetSessionString("RoleName", superAdmin?.RoleName ?? userRoles.First().RoleName);

        return userRoles;
    }

    public void LoadApplications(int userId)
    {
        restPrevileges();
        resetMenus();

        var roles = GetUserRoles(userId);
        var isSuperAdmin = roles.Any(x => x.IsSuperAdministrator);

        List<Application> applications;

        if (isSuperAdmin)
        {
            applications = _context.Applications
                .AsNoTracking()
                .Include(app => app.MenuCategories)
                    .ThenInclude(cat => cat.Menus)
                .Where(app => app.IsActive)
                .ToList();
        }
        else
        {
            var roleIds = roles.Select(x => x.RoleId).ToList();

            var allowedMenuIds = _context.RolesMenus
                .Where(rm => roleIds.Contains(rm.RoleId))
                .Select(rm => rm.MenuId)
                .Distinct()
                .ToList();

            applications = _context.Applications
                .AsNoTracking()
                .Include(app => app.MenuCategories)
                    .ThenInclude(cat => cat.Menus)
                .Where(app => app.IsActive &&
                    app.MenuCategories.Any(cat =>
                        cat.Menus.Any(menu => allowedMenuIds.Contains(menu.Id))))
                .ToList();
        }

        if (applications.Any())
        {
            var jsonSettings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            var serializedApps = JsonConvert.SerializeObject(applications, jsonSettings);
            SetSessionString("Applications", serializedApps);

            selectApplication(applications.First().Id, roles);
        }
    }

    public void selectApplication(int applicationId, List<UserRoleViewModel> userRoles)
    {
        resetMenus();
        Application application = _context.Applications.FirstOrDefault(x => x.Id == applicationId);
        string acronym = application.Acronym ?? "--";
        string Code = application.Code ?? "Index";
        SetSessionString("ApplicationName", acronym);
        SetSessionString("ApplicationCode", Code);
        SetSessionInt32("ApplicationId", applicationId);
        setMenu(applicationId);
        LoadMenus(applicationId, userRoles);
    }

    public void restPrevileges()
    {
        _httpContextAccessor.HttpContext.Session.Remove("Applications");
        _httpContextAccessor.HttpContext.Session.Remove("Previleges");
        _httpContextAccessor.HttpContext.Session.Remove("Role");
        _httpContextAccessor.HttpContext.Session.Remove("menus");
        _httpContextAccessor.HttpContext.Session.Remove("menuCategories");
    }

    private void resetMenus()
    {
        _httpContextAccessor.HttpContext.Session.Remove("MySideMenu");
        _httpContextAccessor.HttpContext.Session.Remove("menus");
        _httpContextAccessor.HttpContext.Session.Remove("menuCategories");
        _httpContextAccessor.HttpContext.Session.Remove("MyTopMenu");
        _httpContextAccessor.HttpContext.Session.Remove("AppDisplay");
    }

    private void setMenu(int applicationId)
    {
        SetSessionInt32("MenuTypeId", (int)menuTypes.General);
        SetSessionString("MenuType", "General Menu");
        SetSessionString("SelectedItem", "");
    }
    
    public void LoadMenus(int applicationId, List<UserRoleViewModel> userRoles)
    {
        var roleIds = userRoles.Select(x => x.RoleId).ToList();
        bool isSuperAdmin = userRoles.Any(x => x.IsSuperAdministrator);

        var allPrivilegesQuery = _context.Menus
            .Include(x => x.MenuCategory).ThenInclude(x => x.MenuType)
            .Include(x => x.MenuCategory).ThenInclude(x => x.Application)
            .Where(x => x.MenuCategory.ApplicationId == applicationId && x.IsActive && !x.IsDeleted);

        if (!isSuperAdmin)
        {
            allPrivilegesQuery = allPrivilegesQuery
                .Where(m => m.RolesMenus.Any(r => roleIds.Any(a=>a==r.RoleId)));
        }

        var privileges = allPrivilegesQuery.Select(s => new UserPrivileges
        {
            Id = s.Id,
            Controller = s.Controller,
            Action = s.Action,
            Title = s.Title,
            CategoryId = s.MenuCategoryId,
            IsMenu = s.IsMenu,
            ApplicationId = s.MenuCategory.ApplicationId,
            MenuTypeId = s.MenuCategory.MenuTypeId,
            PrimaryController = s.MenuCategory.MenuType.PrimaryController,
            MenuCategory = s.MenuCategory
        }).ToList();

        var applicationMenus = privileges
            .Where(p => p.IsMenu && p.ApplicationId == applicationId)
            .Select(p => new MenuDisplay
            {
                Id = p.Id,
                Title = p.Title,
                Controller = p.Controller,
                Action = p.Action,
                MenuCategoryId = p.CategoryId
            })
            .Distinct()
            .ToList();

        var menuCategories = privileges
            .Where(p => p.IsMenu && p.ApplicationId == applicationId)
            .Select(p => p.MenuCategory)
            .Distinct()
            .Select(c => new CategoryDisplay
            {
                Id = c.Id,
                Name = c.Name,
                Icon = c.Icon,
                OrderNumber = c.OrderNumber,
                MenuTypeId = c.MenuTypeId
            })
            .Distinct()
            .ToList();

        var userPrivileges = privileges
            .Select(p => new Priviledges
            {
                id = p.Id,
                controller = p.Controller.ToUpperInvariant(),
                action = p.Action.ToUpperInvariant(),
                menuTypeId = p.MenuTypeId,
                primaryController = p.PrimaryController,
                applicationId = p.ApplicationId.Value
            })
            .Distinct()
            .ToList();

        SetSessionString("Previleges", JsonConvert.SerializeObject(userPrivileges));
        SetSessionString("Role", JsonConvert.SerializeObject(userRoles));
        SetSessionString("menus", JsonConvert.SerializeObject(applicationMenus));
        SetSessionString("menuCategories", JsonConvert.SerializeObject(menuCategories));
    }
    
    public void saveUserLogons(User user, string fingerPrint, string browser, string platform, string timeZone, string userAgent)
    {
        if (!user.UserLogons.Any(x => x.FingerPrint == fingerPrint))
        {
            var verCode = hu_utils.Password._get_password_reset_code(8);
            UserLogon nwLogon = new UserLogon
            {
                UserId = user.Id,
                FingerPrint = fingerPrint,
                Browser = browser,
                Platform = platform,
                TimeZone = timeZone,
                UserAgent = userAgent,
                VerificationCode = verCode,
                IsVerified = true,
                IsActive = true,
                IsDeleted = false,
                LogDate = DateTime.Now
            };
            _context.Add(nwLogon);
            _context.SaveChanges();
        }
    }
}