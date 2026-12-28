using MovieStore.WebApp.Models.Details;

namespace MovieStore.WebApp.Models
{
    public class Movie : AudiovisualWork
    {
        public Summary Summary { get; set; } = new Summary();

        public SingleWorkInformation WorkInformation { get; set; } = new SingleWorkInformation();

        public int Year { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Movie movie &&
                   EqualityComparer<Summary>.Default.Equals(Summary, movie.Summary) &&
                   EqualityComparer<SingleWorkInformation>.Default.Equals(WorkInformation, movie.WorkInformation) &&
                   Year == movie.Year;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Summary, WorkInformation, Year);
        }
    }
}
