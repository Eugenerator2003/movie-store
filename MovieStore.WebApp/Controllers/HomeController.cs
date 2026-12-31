using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MovieStore.WebApp.Models;
using MovieStore.WebApp.Services;
using MovieStore.WebApp.Services.Generators;
using MovieStore.WebApp.ViewModels;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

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
            SetCulture(model.Locale);
            var parameter = GetParameterFromModel(model);
            var works = service.GetTitles(parameter);
            ViewData["Works"] = works;
            ViewData["IsGallery"] = !model.IsTableView;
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

        private static GetTitlesParameter GetParameterFromModel(IndexViewModel model)
        {
            return new GetTitlesParameter()
            {
                Likes = model.Likes,
                Locale = model.Locale,
                Reviews = model.Reviews,
                Page = model.Page,
                Seed = model.Seed,
                PageSize = model.PageSize,
            };
        }

        private static void SetCulture(string? locale)
        {
            var localeCode = SupportedLocalizations.LanguageCodes.FirstOrDefault(l => l.Equals(locale, StringComparison.InvariantCultureIgnoreCase));
            CultureInfo culture;
            if (localeCode != null)
            {
                culture = CultureInfo.GetCultureInfo(localeCode);
            }
            else
            {
                culture = CultureInfo.InvariantCulture;
            }
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }
    }
}
