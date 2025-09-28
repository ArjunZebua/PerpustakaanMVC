using Perpustakaan.Interface;

namespace Perpustakaan.Service
{
    public class LoginLayoutService : ILoginLayout
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public LoginLayoutService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        
        public string GetLayout()
        {
            var user = _httpContextAccessor.HttpContext.User;

            if (user.IsInRole("admin"))
            {
                return "~/Views/Shared/_LayoutAdmin.cshtml";
            }
            else if (user.IsInRole("user"))
            {
                return "~/Views/Shared/_LayoutUser.cshtml";
            }
           
            return "~/Views/Shared/_Layout.cshtml";
        }
    }
}
