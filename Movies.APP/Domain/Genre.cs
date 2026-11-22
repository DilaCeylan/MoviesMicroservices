using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Movies.APP.Domain
{
    // Genre is a Record.
    public class Genre : Record
    {
        // Reference Type: string, array, class and interface
        // are reference types (can be null).
        // Name can't be null and must contain maximum 50 characters.
        [Required, StringLength(50)]
        public string Name { get; set; }

        // Reference Type and Navigation Property:
        // Will be an empty list of MovieGenre if no assignment
        // or no include to a query.
        // For genres-movies many to many relationship.
        public List<MovieGenre> MovieGenres { get; set; }
            = new(); // = new List<MovieGenre>(); can also be written

        // Since we won't update the relational movie data (MovieGenres)
        // through Genre entity, we don't need a MovieIds property here.
        // The relational data will be managed through the Movie entity's
        // GenreIds property.
    }
}
