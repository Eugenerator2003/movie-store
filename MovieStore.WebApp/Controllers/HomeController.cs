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
            var parameter = new GetTitlesParameter()
            {
                Likes = model.Likes,
                Locale = model.Locale,
                Reviews = model.Reviews,
                Page = model.Page,
                Seed = model.Seed,
                PageSize = model.PageSize,
            };
            var works = service.GetTitles(parameter);
            ViewData["Works"] = works;
            if (Request.Headers.ContainsKey("HX-Request"))
            {
                if (model.IsTableView)
                {
                    return PartialView("Table", model);
                }
                else
                {
                    return PartialView("Gallery", model);
                }
            }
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
