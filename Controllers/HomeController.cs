using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RequestViewer.Models;

namespace RequestViewer.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly RequestContext _context;

        public HomeController(ILogger<HomeController> logger, RequestContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index(bool loadReq = false, bool createReq = false)
        {
            List<Request> requests = new();
            if (loadReq)
            {
                requests = _context.Requests.ToList(); 
            }

            ViewData["ShowTable"] = loadReq;
            ViewData["ShowCreateForm"] = createReq;
            
            return View(requests);
        }

        [HttpPost]
        public IActionResult CreateRequest(Request request)
        {
            if (ModelState.IsValid)
            {
                request.Status = false;
                request.TimeRequested = DateTime.Now;
                _context.Requests.Add(request);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index", new { createReq = true });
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
    }
}
