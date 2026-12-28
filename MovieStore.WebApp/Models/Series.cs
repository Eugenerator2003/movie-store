using MovieStore.WebApp.Models.Details;

namespace MovieStore.WebApp.Models
{
    public class Series : AudiovisualWork
    {
        public Summary Information { get; set; } = new Summary();

        public Season[] Seasons { get; set; } = Array.Empty<Season>();

        public override bool Equals(object? obj)
        {
            return obj is Series series &&
                   EqualityComparer<Summary>.Default.Equals(Information, series.Information) &&
                   EqualityComparer<Season[]>.Default.Equals(Seasons, series.Seasons);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Information, Seasons);
        }
    }
}
