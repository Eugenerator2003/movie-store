namespace MovieStore.WebApp.Services
{
    public abstract class BaseGenerator<T> : IGenerator<T>
    {
        public int Seed { get; set; }

        public abstract T Next();
    }
}
