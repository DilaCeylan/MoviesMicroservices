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
    public class MovieUpdateRequest : Record, IRequest<CommandResponse>
    {
        // Copy all the non navigation properties from Movie entity.
        [Required, StringLength(150)]
        public string Name { get; set; }

        public DateTime? ReleaseDate { get; set; }

        [Required, Range(0, double.MaxValue)]
        public decimal? TotalRevenue { get; set; }

        // Modify (1 to many) or add (many to many) the relationship properties.
        // For movies-director one to many relationship.
        [Required]
        public int? DirectorId { get; set; }

        // For movies-genres many to many relationship.
        [Required]
        public List<int> GenreIds { get; set; }
    }

    // MovieUpdateHandler inherits the DbService class for Movie entity type,
    // therefore Movie entity database operations of the DbService
    // class can be used in this class.
    public class MovieUpdateHandler : DbService<Movie>,
        IRequestHandler<MovieUpdateRequest, CommandResponse>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public MovieUpdateHandler(DbContext db) : base(db)
        {
        }

        // Override the DbQuery method of the base DbService class to
        // include the MovieGenre entities to the query. Therefore
        // during update operation, the related MovieGenre entities
        // will be deleted first and then new related MovieGenre entities
        // will be inserted through the GenreIds property of the
        // MovieUpdateRequest instance.
        protected override IQueryable<Movie> DbQuery()
        {
            return base.DbQuery().Include(m => m.MovieGenres);
            // m: Movie entity delegate.
        }

        // Checks whether the movie with the same trimmed and
        // case sensitive name other than the request record
        // exists in the Movies database table first. If it doesn't exist,
        // gets the Movie entity by ID and if found updates the Movie
        // entity mapped from the MovieUpdateRequest instance in the Movies
        // database table.
        public async Task<CommandResponse> Handle(MovieUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(m => m.Id != request.Id &&
                m.Name == request.Name.Trim(), cancellationToken))
                return Error("Movie with the same name exists!");

            // Get the Movie entity by ID from the Movies database table
            // and check if it is null.
            var movieEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (movieEntity is null)
                return Error("Movie not found!");

            // Delete the related MovieGenre entities first.
            if (request.GenreIds is not null)
                DbRemove(movieEntity.MovieGenres);

            movieEntity.Name = request.Name.Trim();
            movieEntity.ReleaseDate = request.ReleaseDate;
            movieEntity.TotalRevenue = request.TotalRevenue ?? 0;
            movieEntity.DirectorId = request.DirectorId ?? 0;
            movieEntity.GenreIds = request.GenreIds;
            await DbUpdateAsync(movieEntity, cancellationToken);

            return Success(movieEntity.Id, "Movie updated successfully.");
        }
    }
}
