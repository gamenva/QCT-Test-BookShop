using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;


namespace Bookstore.Web.Areas
{
    public static class AdminAreaRegistration
    {
        public static void Configure(IApplicationBuilder app) {
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapAreaControllerRoute(
                    "Admin_default",
                    "Admin_default",
                    "{controller=Home}/{action=Index}/{id?}",
                    new[] { "Bookstore.Web.Areas.Admin.Controllers" }
                );
            });
        }
    }
}
