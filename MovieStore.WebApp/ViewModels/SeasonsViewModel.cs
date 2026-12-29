using MovieStore.WebApp.Models;

namespace MovieStore.WebApp.ViewModels
{
    public class SeasonsViewModel
    {
        public int Index { get; set; }

        public Season[] Seasons { get; set; } = Array.Empty<Season>();
    }
}
