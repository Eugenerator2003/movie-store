using MovieStore.WebApp.Models.Details;

namespace MovieStore.WebApp.ViewModels
{
    public class SingleWorkInformationViewModel
    {
        public SingleWorkInformation Information { get; set; } = new SingleWorkInformation();

        public string Index { get; set; } = string.Empty;
    }
}
