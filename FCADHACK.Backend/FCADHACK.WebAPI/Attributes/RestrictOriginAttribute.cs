using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System;
namespace FCADHACK {
    public class RestrictOriginAttribute : Attribute, IAuthorizationFilter
    {
        public async void OnAuthorization(AuthorizationFilterContext context)
        {
            var dbContext = (FCADHACKDbContext)context.HttpContext.RequestServices.GetService(typeof(FCADHACKDbContext));
            var origin = context.HttpContext.Request.Headers["Origin"].FirstOrDefault();

            if (origin != null)
            {
                var allowedOrigins = await dbContext.DataSources.Select(x => x.Source).ToListAsync();

                if (!allowedOrigins.Contains(origin))
                {
                    context.Result = new ForbidResult(); // Запрещено
                }
            }
            context.Result = new ForbidResult();
        }
    }        
}