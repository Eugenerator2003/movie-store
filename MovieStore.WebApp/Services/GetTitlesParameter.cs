namespace MovieStore.WebApp.Services
{
    public class GetTitlesParameter
    {
        public long Seed { get; set; }

        public float Reviews { get; set; }

        public float Likes { get; set; }

        public string Locale { get; set; } = string.Empty;

        public int Page { get; set; }

        public int PageSize { get; set; }
    }
}
