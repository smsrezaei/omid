using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HomeController(IHttpContextAccessor httpContextAccessor) { 
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult Index()
        {
            //_httpContextAccessor.HttpContext.Request.QueryString["id"];
            return View();
        }
        public IActionResult RedirectFromBank() {
            var query = _httpContextAccessor.HttpContext.Request.QueryString.Value.Replace("?", "");

            var queries = query.Split("&");
            int Status;
            string Message;
            long OrderId;
            string Rrn;

            return View();
        }
    }
}
