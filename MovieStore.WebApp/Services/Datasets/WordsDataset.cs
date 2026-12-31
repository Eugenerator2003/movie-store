namespace MovieStore.WebApp.Services.Datasets
{
    public abstract class WordsDataset
    {
        private readonly string path;

        private string[]? words;

        public WordsDataset(IWebHostEnvironment env, string fileFolder, string fileName)
        {
            path = Path.Combine(env.WebRootPath, fileFolder, fileName);
        }

        public string[] GetWords()
        {
            if (words == null)
            {
                ReadWords();
            }
            return words!;
        }

        private void ReadWords()
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException();
            }
            words = File.ReadAllLines(path);
        }
    }
}