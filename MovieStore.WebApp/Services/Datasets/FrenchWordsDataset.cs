namespace MovieStore.WebApp.Services.Datasets
{
    public class FrenchWordsDataset : WordsDataset, IWordsDataset
    {
        public FrenchWordsDataset(IWebHostEnvironment env, string fileFolder = "locale", string fileName = "francais.txt") : base(env, fileFolder, fileName)
        {
        }
    }
}
