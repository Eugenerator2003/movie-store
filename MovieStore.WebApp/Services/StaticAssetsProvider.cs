namespace MovieStore.WebApp.Services
{
    public abstract class StaticAssetsProvider : IStaticResourceProvider
    {
        protected readonly IWebHostEnvironment env;

        protected readonly string assets;

        protected readonly string files;

        public StaticAssetsProvider(IWebHostEnvironment env, string filesFolder, string assetsFolder = "assets")
        {
            this.env = env;
            assets = assetsFolder;
            files = filesFolder;
        }

        public string[] GetNames()
        {
            var resourcesDirectory = Path.Combine(assets, files);
            return Directory.GetFiles(resourcesDirectory);
        }
    }
}
