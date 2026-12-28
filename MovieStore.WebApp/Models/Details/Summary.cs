namespace MovieStore.WebApp.Models.Details
{
    public class Summary
    {
        public int Index { get; set; }

        public string Country { get; set; } = string.Empty;

        public Genre Genre { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Slogan { get; set; } = string.Empty;

        public int Rating { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Summary information &&
                   Index == information.Index &&
                   Country == information.Country &&
                   Genre == information.Genre &&
                   Title == information.Title &&
                   Slogan == information.Slogan &&
                   Rating == information.Rating;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Index, Country, Genre, Title, Slogan, Rating);
        }
    }
}
