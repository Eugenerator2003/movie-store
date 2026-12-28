namespace MovieStore.WebApp.Models.Details
{
    public class SingleWorkInformation
    {
        public int Likes { get; set; }

        public int Duration { get; set; }

        public string Director { get; set; } = string.Empty;

        public string[] Actors { get; set; } = Array.Empty<string>();

        public Review[] Reviews { get; set; } = Array.Empty<Review>();

        public Trailer Trailer { get; set; } = new Trailer();

        public override bool Equals(object? obj)
        {
            return obj is SingleWorkInformation information &&
                   Likes == information.Likes &&
                   Duration == information.Duration &&
                   Director == information.Director &&
                   EqualityComparer<string[]>.Default.Equals(Actors, information.Actors) &&
                   EqualityComparer<Review[]>.Default.Equals(Reviews, information.Reviews) &&
                   EqualityComparer<Trailer>.Default.Equals(Trailer, information.Trailer);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Likes, Duration, Director, Actors, Reviews, Trailer);
        }
    }
}
