using System.Data;
using System.Data.Entity;
using Microsoft.AspNetCore.Mvc;
using AIMS.Utilities;

namespace AIMS.Models
{
    public class DataLevelAuthorization : Controller
    {
        private readonly AIMSContext _context = new AIMSContext();
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CurrentUser _currentUser;
        public DataLevelAuthorization(AIMSContext context, IHttpContextAccessor httpContextAccessor, CurrentUser currentUser)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _currentUser = currentUser;
        }

        List<string> actions = new List<string>();
       
        private bool CanGetAllBranches()
        {
            return actions.Contains("GetAllBranches");
        }

        private bool CanGetAllDepartments()
        {
            return actions.Contains("CanGetAllDepartments");
        }
        private bool CanGetChildDepartmentBatches()
        {
            return actions.Contains("GetChildDepartmentBatches");
        }

        private bool CanGetAssignedDepartmentBatches()
        {
            return actions.Contains("GetAssignedDepartmentBatches");
        }
        private bool CanGetChildDepartmentBatchesInYourCampus()
        {
            return actions.Contains("GetChildDepartmentBatchesInYourCampus");
        }
        private bool CanGetAllBranchDepartments()
        {
            return actions.Contains("CanGetAllBranchDepartments");
        }
    }
}