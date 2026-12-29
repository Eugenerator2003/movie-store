using System.Text;

namespace MovieStore.WebApp.Utils
{
    public class StringProccessing
    {
        public static string ConcatWithSeparator(IEnumerable<string> strings, string separator = "")
        {
            StringBuilder sb = new StringBuilder();
            var stringsArray = strings.ToArray();
            for(int i = 0; i < stringsArray.Length; i++)
            {
                sb.Append(stringsArray[i]);
                if (i < stringsArray.Length - 1)
                {
                    sb.Append(separator);
                }
            }
            return sb.ToString();
        }
    }
}
