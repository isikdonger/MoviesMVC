using System.ComponentModel;

namespace APP.Models
{
    // Movie data stored in session.
    public class FavoriteMovieResponse
    {
        public int MovieId { get; set; }

        [DisplayName("Movie Name")]
        public string MovieName { get; set; }

        [DisplayName("Director")]
        public string DirectorName { get; set; }

        [DisplayName("Total Revenue")]
        public decimal TotalRevenue { get; set; }
    }
}
