namespace MovieStore.WebApp.Services.TrailerResources
{
    public class StaticSfxProvider : StaticAssetsProvider
    {
        public StaticSfxProvider(IWebHostEnvironment env, string filesFolder = "sfx", string assetsFolder = "assets") 
            : base(env, filesFolder, assetsFolder)
        {
        }
    }
}
