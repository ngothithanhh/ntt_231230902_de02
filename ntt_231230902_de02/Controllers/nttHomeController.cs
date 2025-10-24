using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ntt_231230902_de02.Models;

namespace ntt_231230902_de02.Controllers
{
    public class nttHomeController : Controller
    {
        private readonly ILogger<nttHomeController> _logger;

        public nttHomeController(ILogger<nttHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult nttIndex()
        {
            return View();
        }

        public IActionResult nttPrivacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult nttAbout()
        {
            return View();
        }
    }
}
