namespace MovieStore.WebApp.Services.Generators
{
    public interface IGenerator<T>
    {
        int Seed { get; set; }

        T Next();
    }
}
