using MovieStore.WebApp.Models.Details;

namespace MovieStore.WebApp.Models
{
    public class Episode
    {
        public string Title { get; set; } = string.Empty;

        public SingleWorkInformation Information { get; set; } = new SingleWorkInformation();

        public override bool Equals(object? obj)
        {
            return obj is Episode episode &&
                   Title == episode.Title &&
                   EqualityComparer<SingleWorkInformation>.Default.Equals(Information, episode.Information);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Title, Information);
        }
    }
}
