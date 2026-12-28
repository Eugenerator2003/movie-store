namespace MovieStore.WebApp.Models.Details
{
    public class Review
    {
        public string Author { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public override bool Equals(object? obj)
        {
            return obj is Review review &&
                   Author == review.Author &&
                   Text == review.Text;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Author, Text);
        }
    }
}
