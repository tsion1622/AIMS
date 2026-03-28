using AIMS.Models;

namespace AIMS.Utilities;

public class CurrentUser
{
    private readonly AIMSContext _context = new AIMSContext();
    private readonly IHttpContextAccessor _httpContext;
    public CurrentUser(AIMSContext context, IHttpContextAccessor httpContext)
    {
        _context = context;
        _httpContext = httpContext;
    }

    public   int GetActionBy()
    {
        return _httpContext.HttpContext.Session.GetInt32("ActionBy") != null ? (int)_httpContext.HttpContext.Session.GetInt32("ActionBy") : 0;
    }
    public   int GetUserId()
    {
        return _httpContext.HttpContext.Session.GetInt32("UserId") != null ? (int)_httpContext.HttpContext.Session.GetInt32("UserId") : 0;
    }

    public  int BatchId()
    {
        return _httpContext.HttpContext.Session.GetInt32("BatchId") != null ? (int)_httpContext.HttpContext.Session.GetInt32("BatchId") : 0;
    }

    public  int Section()
    {
      return _httpContext.HttpContext.Session.GetInt32("Section") != null ? (int)_httpContext.HttpContext.Session.GetInt32("Section") : 0;
    }

    public int GetCourseAllocationId()
    {
        if (_httpContext.HttpContext.Session.GetInt32("CourseAllocationId") == null)
            return 0;
        return _httpContext.HttpContext.Session.GetInt32("CourseAllocationId").Value;
    }
}

