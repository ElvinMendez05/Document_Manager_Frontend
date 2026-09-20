using Document_Manager_Frontend.Helper;
using Document_Manager_Frontend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Document_Manager_Frontend.ViewComponents
{
    public class UserInfoViewComponent : ViewComponent
    {
        private readonly IHttpContextAccessor _context;

        public UserInfoViewComponent(IHttpContextAccessor context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var token = _context.HttpContext?
                .Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return View(null);

            var name = JwtHelper.GetClaim(token, "name");
            var email = JwtHelper.GetClaim(token, "email");
            var role = JwtHelper.GetClaim(token, "role");

            var model = new UserInfoModel
            {
                Name = name,
                Email = email,
                Role = role
            };

            return View(model);
        }
    }
}
