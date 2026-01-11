using Demo.PL.Models;
using Demo.PL.Serivces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
   [Authorize]
    //[Authorize(AuthenticationSchemes ="Cookies")]
    //[Authorize(AuthenticationSchemes ="jwt")]
    //[Authorize(Roles ="Admin")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IScopedService scoped1;
        private readonly IScopedService scoped2;
        private readonly ITransientService transient1;
        private readonly ITransientService transient2;
        private readonly ISingletonService singleton1;
        private readonly ISingletonService singleton2;

        public HomeController(ILogger<HomeController> logger,IScopedService scoped1, IScopedService scoped2,ITransientService transient1, ITransientService transient2,ISingletonService singleton1, ISingletonService singleton2) //Ask CLR To Create 
        {
            _logger = logger;
            this.scoped1 = scoped1;
            this.scoped2 = scoped2;
            this.transient1 = transient1;
            this.transient2 = transient2;
            this.singleton1 = singleton1;
            this.singleton2 = singleton2;
        }

	
		public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public string TestLifeTime()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append($"Scoped1: { scoped1.GetGuid()}\n");
            builder.Append($"Scoped2: { scoped2.GetGuid()}\n\n");

            builder.Append($"transient1: { transient1.GetGuid()}\n");
            builder.Append($"transient2: {transient2.GetGuid()}\n\n");
            builder.Append($"singleton1: {singleton1.GetGuid()}\n");
            builder.Append($"singleton2: {singleton2.GetGuid()}\n\n");
            return builder.ToString();
        }
    }
}
