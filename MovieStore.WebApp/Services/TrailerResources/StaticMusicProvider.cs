namespace MovieStore.WebApp.Services.TrailerResources
{
    public class StaticMusicProvider : StaticAssetsProvider
    {
        public StaticMusicProvider(IWebHostEnvironment env, string filesFolder = "music", string assetsFolder = "assets") 
            : base(env, filesFolder, assetsFolder)
        {
        }
    }
}
