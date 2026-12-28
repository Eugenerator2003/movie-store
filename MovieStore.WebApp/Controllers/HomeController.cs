using Microsoft.AspNetCore.Mvc;
using MovieStore.WebApp.Models;
using MovieStore.WebApp.Services;
using MovieStore.WebApp.Services.Generators;
using MovieStore.WebApp.ViewModels;
using System.Diagnostics;

namespace MovieStore.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly MovieService service;

        public HomeController(MovieService service)
        {
            this.service = service;
        }

        public IActionResult Index(IndexViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model = new IndexViewModel();
            }
            var works = service.GetTitles(model.Seed, model.Page, model.PageSize);
            ViewData["Works"] = works;
            return View(model);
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
