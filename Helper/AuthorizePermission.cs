using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;

namespace AHKAPIs.Heler
{
    public class AuthorizationPermission : AuthorizeAttribute, IAuthorizationFilter
    {
        public string Permissions { get; set; }

        public void OnAuthorization(AuthorizationFilterContext context)
        { 
            var userName = context.HttpContext.User.Identity.Name;
            var assignedPermissionsForUser = "buyer"; //this will be (,) activity code for user who send request
            var requiredPermissions = Permissions.Split(","); 
            foreach (var x in requiredPermissions)
            {
                if (assignedPermissionsForUser.Contains(x))
                    return; 
            }

            context.Result = new UnauthorizedResult();
            return;
        }
    }

}