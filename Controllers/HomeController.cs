using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegistrationPortal.Models;

namespace RegistrationPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var user = HttpContext.User.Identity?.Name ?? "Anonymous";


          //  _logger.LogInformation("Index page accessed by {User} from IP {IP} at {Time} ",
            //    user,ip,DateTime.UtcNow);
            return View();
            
        }

        [Authorize]
        public IActionResult Privacy()
        {
            _logger.LogInformation("Index page was accessed at {Time}", DateTime.UtcNow);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
