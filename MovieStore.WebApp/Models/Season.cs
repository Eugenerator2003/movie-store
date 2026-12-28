using MovieStore.WebApp.Models.Details;

namespace MovieStore.WebApp.Models
{
    public class Season
    {
        public Episode[] Episodes { get; set; } = Array.Empty<Episode>();

        public int Year { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Season season &&
                   EqualityComparer<Episode[]>.Default.Equals(Episodes, season.Episodes) &&
                   Year == season.Year;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Episodes, Year);
        }
    }
}
