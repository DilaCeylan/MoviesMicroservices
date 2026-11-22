using CORE.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Movies.APP.Domain
{
    // Movie is a Record.
    public class Movie : Record
    {
        // Reference Type:
        // Name can't be null and must contain maximum 150 characters.
        [Required, StringLength(150)]
        public string Name { get; set; }

        // Value Type: ? after the type is used to make the value type act
        // like reference type.
        // ReleaseDate can be null since ? is used after the type and
        // will be null if no value is assigned.
        public DateTime? ReleaseDate { get; set; }

        // Value Type:
        // TotalRevenue can't be null and will have the default value 0
        // if no value is assigned.
        public decimal TotalRevenue { get; set; }

        // Value Type:
        // DirectorId can't be null and will have the default value 0
        // if no value is assigned.
        // For movies-director one to many relationship.
        public int DirectorId { get; set; } // foreign key to the Director entity

        // Reference Type and Navigation Property:
        // Will be null if no assignment or no include to a query.
        // For movies-director one to many relationship.
        public Director Director { get; set; }

        // Reference Type and Navigation Property:
        // Will be an empty list of MovieGenre if no assignment
        // or no include to a query.
        // For movies-genres many to many relationship.
        public List<MovieGenre> MovieGenres { get; set; }
            = new(); // = new List<MovieGenre>(); can also be written

        // This property helps to easily manage the MovieGenres relational
        // entities by Movie entity's Genre Id values.
        // NotMapped attribute means no column in the Movies table will be
        // created for this property.
        [NotMapped]
        public List<int> GenreIds
        {
            // Returns the Genre Id values of the Movie entity.
            get => MovieGenres.Select(movieGenreEntity
                => movieGenreEntity.GenreId).ToList();

            // Sets the MovieGenres relational entities of the Movie entity
            // by the assigned Genre Id values.
            set => MovieGenres = value.Select(genreIdValue => new MovieGenre
            {
                GenreId = genreIdValue
            }).ToList();
        }
    }
}
