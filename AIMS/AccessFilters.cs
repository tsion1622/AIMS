using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace AIMS;
public class AccessFilters : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var controllerActionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;
        if (controllerActionDescriptor != null)
        {
            if (controllerActionDescriptor.MethodInfo?.GetCustomAttributes(inherit: true)?.Any(a => a.GetType().Equals(typeof(SkipThisTaskAttribute))) ?? false)
                return;

            if (controllerActionDescriptor.ControllerTypeInfo?.GetCustomAttributes(typeof(SkipThisTaskAttribute), true)?.Any() ?? false)
                return;
        }
        var actionName = ((ControllerBase)context.Controller).ControllerContext.ActionDescriptor.ActionName;
        var controllerName = ((ControllerBase)context.Controller).ControllerContext.ActionDescriptor.ControllerName;

        var controller = context.Controller as Controller;

        if (!controller.ViewData.ContainsKey("Title"))
        {
            controller.ViewData.Add("Title", $"{controllerName} / {actionName}");
        }

        if (!controller.ViewData.ContainsKey("action"))
        {
            controller.ViewData.Add("action", actionName);
        }

        if (!controller.ViewData.ContainsKey("pageName"))
        {
            controller.ViewData.Add("pageName", controllerName);
        }

        var userId = context.HttpContext.Session.GetInt32("UserId");
        var studentId = context.HttpContext.Session.GetInt32("StudentId");
        string actionControllerPer = controllerName.ToLower() + "_" + actionName.ToLower();

        string[] publicExceptions =
        {
            "home_login",
            "home_forgotpassword",
            "users_login",
            "home_index",
            "studentportal_login",
            "studentportal_logout",
        };

        if (studentId != null && userId == null)
        {
            if (controllerName.Equals("StudentPortal", StringComparison.OrdinalIgnoreCase)
                || publicExceptions.Contains(actionControllerPer))
            {
                return;
            }

            context.Result = new RedirectResult("~/StudentPortal/Index");
            return;
        }

        if (userId == null)
        {
            if (publicExceptions.Contains(actionControllerPer))
            {
                return;
            }

            context.Result = new RedirectResult("~/Home/Index");
            return;
        }

        if (context.Filters.Any(x => x.GetType() == typeof(Microsoft.AspNetCore.Mvc.Authorization.AllowAnonymousFilter)))
            return;

        // string _roles = context.HttpContext.Session.GetString("Roles");
        //var menus = JsonConvert.DeserializeObject<List<Priviledges>>(context.HttpContext.Session.GetString("Previleges"));
        //if (!menus.Any(s => s.action.ToLower() == actionName.ToLower() && s.controller.ToLower() == controllerName.ToLower()))
        //{

        //    if (!controller.TempData.ContainsKey("Unauthorized"))
        //    {
        //        controller.TempData.Add("Unauthorized", "You are not authorized to access this feature!");
        //        context.Result = new RedirectResult("~/");
        //    }
        //    return;
        //}
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {

        // our code after action executes
    }
}
public class SkipThisTaskAttribute : Attribute { }
