using CORE.Domain;

namespace Movies.APP.Domain
{
    // MovieGenre is a Record.
    // For movies-genres many to many relationship.
    public class MovieGenre : Record
    {
        // Value Type:
        // MovieId can't be null and will have the default value 0
        // if no value is assigned.
        public int MovieId { get; set; } // foreign key to the Movie entity

        // Reference Type and Navigation Property:
        // Will be null if no assignment or no include to a query.
        public Movie Movie { get; set; }

        // Value Type:
        // GenreId can't be null and will have the default value 0
        // if no value is assigned.
        public int GenreId { get; set; } // foreign key to the Genre entity

        // Reference Type and Navigation Property:
        // Will be null if no assignment or no include to a query.
        public Genre Genre { get; set; }
    }
}
