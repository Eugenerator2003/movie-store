namespace MovieStore.WebApp.Services
{
    public abstract class StaticAssetsProvider : IStaticResourceProvider
    {
        protected readonly IWebHostEnvironment env;

        protected readonly string assets;

        protected readonly string files;

        private string[]? names;

        public StaticAssetsProvider(IWebHostEnvironment env, string filesFolder, string assetsFolder = "assets")
        {
            this.env = env;
            assets = assetsFolder;
            files = filesFolder;
        }

        public string[] GetNames()
        {
            if (names == null)
            {
                var resourcesDirectory = Path.Combine(env.WebRootPath, assets, files);
                if (!Directory.Exists(resourcesDirectory))
                {
                    throw new DirectoryNotFoundException(resourcesDirectory);
                }
                names = Directory.GetFiles(resourcesDirectory).Select(Path.GetFileName).ToArray()!;
            }
            return names;
        }
    }
}
