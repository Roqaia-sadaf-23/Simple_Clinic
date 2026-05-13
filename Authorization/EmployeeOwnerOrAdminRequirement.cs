using Microsoft.AspNetCore.Authorization;

namespace Simple_Clinic.Authorization
{
    public class EmployeeOwnerOrAdminRequirement: IAuthorizationRequirement
    {
    }
}
