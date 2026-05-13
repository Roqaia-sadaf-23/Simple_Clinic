using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Simple_Clinic.Authorization
{
    //EmployeeOwnerOrAdminRequirement
    public class EmployeeOwnerOrAdminHandler : 
        AuthorizationHandler<EmployeeOwnerOrAdminRequirement, int>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            EmployeeOwnerOrAdminRequirement requirement,
            int EmployeeId)
        {
            // Admin override
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Ownership check
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userId, out int authenticatedEmployeeId) &&
                authenticatedEmployeeId == EmployeeId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }




}
