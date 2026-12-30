namespace MovieStore.WebApp.Services.TrailerResources
{
    public class StaticClipsProvider : StaticAssetsProvider
    {
        public StaticClipsProvider(IWebHostEnvironment env, string filesFolder = "clips", string assetsFolder = "assets") 
            : base(env, filesFolder, assetsFolder)
        {
        }
    }
}
