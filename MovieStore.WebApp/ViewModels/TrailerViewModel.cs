using MovieStore.WebApp.Models.Details;

namespace MovieStore.WebApp.ViewModels
{
    public class TrailerViewModel
    {
        public string Title { get; set; } = string.Empty;

        public Trailer Trailer { get; set; } = new Trailer();

        public string Index { get; set; } = string.Empty;
    }
}
