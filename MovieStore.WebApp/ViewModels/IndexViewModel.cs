namespace MovieStore.WebApp.ViewModels
{
    public class IndexViewModel
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;

        public long Seed { get; set; } = 123456789;

        public float Likes { get; set; } = 5.0f;

        public float Reviews { get; set; } = 5.0f;

        public string Locale { get; set; } = string.Empty;

        public bool IsTableView { get; set; } = true;
    }
}
