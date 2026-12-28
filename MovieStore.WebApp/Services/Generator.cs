namespace MovieStore.WebApp.Services
{
    public interface Generator<T>
    {
        int Seed { get; set; }

        T Next();
    }
}
