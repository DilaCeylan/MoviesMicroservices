using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;

namespace Movies.APP.Features.Movies
{
    // Delete operation will be performed by the Id property inherited
    // from the Record base class. Therefore, no additional properties
    // are needed to be defined.
    public class MovieRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    // MovieRemoveHandler class injects the DbContext instance for
    // querying and deleting an existing movie in the Movies database
    // table.
    public class MovieRemoveHandler : DbService<Movie>,
        IRequestHandler<MovieRemoveRequest, CommandResponse>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public MovieRemoveHandler(DbContext db) : base(db)
        {
        }

        // Override the DbQuery method of the base DbService class to
        // include the MovieGenre entities to the query. Therefore
        // during delete operation, the related MovieGenre entities
        // will be deleted first. Then the movie entity will be deleted.
        protected override IQueryable<Movie> DbQuery()
        {
            return base.DbQuery().Include(m => m.MovieGenres);
            // m: Movie entity delegate.
        }

        // Deletes an existing movie from the Movies database table
        // with the related MovieGenre entities if it is found by request's ID.
        public async Task<CommandResponse> Handle(MovieRemoveRequest request,
            CancellationToken cancellationToken)
        {
            // Get the Movie entity by ID from the Movies database table
            // and check whether it is null or not.
            var movieEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (movieEntity is null)
                return Error("Movie not found!");

            // Delete the related MovieGenre entities first.
            DbRemove(movieEntity.MovieGenres);

            // Then delete the Movie entity from the Movies database table.
            await DbRemoveAsync(movieEntity, cancellationToken);

            return Success(movieEntity.Id, "Movie deleted successfully.");
        }
    }
}
