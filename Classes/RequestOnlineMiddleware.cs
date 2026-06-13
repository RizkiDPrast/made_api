using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using made_api.Data;
using made_api.Services;

namespace made_api.Classes
{
    public class RequestOnlineMiddleware
    {
        RequestDelegate next;
        IConnectionManager manager;
        public RequestOnlineMiddleware(RequestDelegate next)
        {
            this.next = next;
        }
        public async Task InvokeAsync(HttpContext context, IConnectionManager manager, ApplicationDbContext db)
        {
            await manager.UpdateAllUserStatus(db, context.User.Identity.Name);
            this.manager = manager;
            await next(context);
        }

    }

}