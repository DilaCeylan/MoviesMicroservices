using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Movies.APP.Domain;

namespace Movies.APP.Features.Movies
{
    // Request properties are created according to the data that
    // will be retrieved from APIs.
    public class MovieAddRequest : Record, IRequest<CommandResponse>
    {
        // Copy all the non navigation properties from Movie entity.
        // Name is required and can be maximum 150 characters.
        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(150, ErrorMessage = "{0} must be maximum {1} characters!")]
        public string Name { get; set; }

        public DateTime? ReleaseDate { get; set; }

        /*
        The type changed from decimal to decimal? to be able to use [Required]
        attribute. If the type is decimal, the default value will be 0 and
        the validation will always be successful even if no value is assigned.
        */
        [Required(ErrorMessage = "{0} is required!")]
        [Range(0, double.MaxValue, ErrorMessage = "{0} must be {1} or greater!")]
        public decimal? TotalRevenue { get; set; }

        // Modify (1 to many) or add (many to many) the relationship properties.
        /*
        The type changed from int to int? to be able to use [Required] attribute.
        If the type is int, the default value will be 0 and the validation will
        always be successful even if no value is assigned.
        */
        // For movies-director one to many relationship.
        [Required(ErrorMessage = "{0} is required!")]
        public int? DirectorId { get; set; }

        // For movies-genres many to many relationship.
        [Required(ErrorMessage = "At least one genre is required!")]
        public List<int> GenreIds { get; set; }
    }

    // MovieAddHandler inherits the DbService class for Movie entity type,
    // therefore Movie entity database operations of the DbService
    // class can be used in this class.
    public class MovieAddHandler : DbService<Movie>,
        IRequestHandler<MovieAddRequest, CommandResponse>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public MovieAddHandler(DbContext db) : base(db)
        {
        }

        // Checks whether the movie with the same trimmed and
        // case sensitive name exists in the Movies database table
        // first. If it doesn't exist, inserts the Movie entity
        // mapped from the MovieAddRequest instance to the Movies
        // database table.
        public async Task<CommandResponse> Handle(
            MovieAddRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(m =>
                m.Name == request.Name.Trim(), cancellationToken))
                return Error("Movie with the same name exists!");
            // m: Movie entity delegate.

            var movieEntity = new Movie
            {
                Name = request.Name.Trim(),
                ReleaseDate = request.ReleaseDate,
                TotalRevenue = request.TotalRevenue ?? 0,
                DirectorId = request.DirectorId ?? 0,
                // ??: Null coalescing operator: If request.DirectorId is
                // null assign 0 else assign request.DirectorId value.
                GenreIds = request.GenreIds
            };
            await DbAddAsync(movieEntity, cancellationToken);

            // Entity's Id value will be updated by the database after insert.
            return Success(movieEntity.Id, "Movie created successfully.");
        }
    }
}
