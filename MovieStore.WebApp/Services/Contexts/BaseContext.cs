namespace MovieStore.WebApp.Services.Contexts
{
    public abstract class BaseContext
    {
        public virtual string Locale { get; set; } = string.Empty;

        public virtual FakerWordService? WordService { get; set; } 
    }
}
