using MovieStore.WebApp.Services;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace MovieStore.WebApp.ViewModels
{
    public class IndexViewModel
    {
        [DisplayName("Page")]
        public int Page { get; set; } = 1;

        [DisplayName("PageSize")]
        public int PageSize { get; set; } = 20;

        [DisplayName("Seed")]
        public long Seed { get; set; } = 123456789;

        [DisplayName("Likes")]
        [Range(0.0, 10.0)]
        public float Likes { get; set; } = 5.0f;

        [DisplayName("Reviews")]
        [Range(0.0, 10.0)]
        public float Reviews { get; set; } = 5.0f;

        [DisplayName("Language")]
        public string Locale { get; set; } = SupportedLocalizations.LanguageCodes[0];

        [DisplayName("TableView")]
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
