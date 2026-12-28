using MovieStore.WebApp.Models.Details;

namespace MovieStore.WebApp.Models
{
    public class Series : AudiovisualWork
    {
        public Summary Summary { get; set; } = new Summary();

        public Season[] Seasons { get; set; } = Array.Empty<Season>();

        public override bool Equals(object? obj)
        {
            return obj is Series series &&
                   EqualityComparer<Summary>.Default.Equals(Summary, series.Summary) &&
                   EqualityComparer<Season[]>.Default.Equals(Seasons, series.Seasons);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Summary, Seasons);
        }
    }
}
