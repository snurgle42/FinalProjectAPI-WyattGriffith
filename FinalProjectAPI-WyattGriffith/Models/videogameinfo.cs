using Microsoft.Identity.Client;

namespace FinalProjectAPI_WyattGriffith.Models
{
    public class videogameinfo
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Platform { get; set; }
        public string Developer { get; set; }
        public int ReleaseYear { get; set; }

    }
}
