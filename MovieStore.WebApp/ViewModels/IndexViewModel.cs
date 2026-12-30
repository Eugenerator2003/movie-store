using MovieStore.WebApp.Services;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MovieStore.WebApp.ViewModels
{
    public class IndexViewModel
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;

        public long Seed { get; set; } = 123456789;

        [Range(0.0, 10.0)]
        public float Likes { get; set; } = 5.0f;

        [Range(0.0, 10.0)]
        public float Reviews { get; set; } = 5.0f;

        public string Locale { get; set; } = SupportedLocalizations.LanguageCodes[0];

        public bool IsTableView { get; set; } = true;

        public List<SelectListItem> AvailableLocales { get; }

        public IndexViewModel()
        {
            AvailableLocales = new List<SelectListItem>();
            for(int i = 0; i < SupportedLocalizations.Languages.Length; i++)
            {
                AvailableLocales.Add(new SelectListItem()
                {
                    Text = SupportedLocalizations.Languages[i],
                    Value = SupportedLocalizations.LanguageCodes[i]
                });
            }
        }
    }
}
