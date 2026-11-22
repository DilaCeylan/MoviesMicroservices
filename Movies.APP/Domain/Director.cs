using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Movies.APP.Domain
{
    // Director is a Record.
    public class Director : Record
    {
        // Reference Type: string, array, class and interface
        // are reference types (can be null).
        // FirstName can't be null and must contain maximum 50 characters.
        [Required, StringLength(50)]
        public string FirstName { get; set; }

        // Reference Type:
        // LastName can't be null and must contain maximum 50 characters.
        [Required, StringLength(50)]
        public string LastName { get; set; }

        // Value Type:
        // IsRetired can't be null and will have the default value false
        // if no value is assigned.
        public bool IsRetired { get; set; }

        // Reference Type and Navigation Property:
        // Navigation properties are used to navigate from one entity
        // to another related entity to get or set related data.
        // Will be an empty list of Movie if no assignment
        // or no include to a query.
        // For director-movies one to many relationship.
        public List<Movie> Movies { get; set; }
            = new(); // = new List<Movie>(); can also be written
    }
}
