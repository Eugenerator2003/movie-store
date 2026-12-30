using MovieStore.WebApp.Models.Details;

namespace MovieStore.WebApp.Models
{
    public abstract class AudiovisualWork
    {
        public int Index { get; set; }

        public Summary Summary { get; set; }  = new Summary();
    }
}
