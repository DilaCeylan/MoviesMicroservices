using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;

namespace Movies.APP.Features.Genres
{
    // Delete operation will be performed by the Id property inherited
    // from the Record base class. Therefore, no additional properties
    // are needed to be defined.
    public class GenreRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    // GenreRemoveHandler class injects the DbContext instance for
    // querying and deleting an existing genre in the Genres database
    // table.
    public class GenreRemoveHandler : DbService<Genre>,
        IRequestHandler<GenreRemoveRequest, CommandResponse>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public GenreRemoveHandler(DbContext db) : base(db)
        {
        }

        // Deletes an existing genre from the Genres database table if
        // it is found by request's ID.
        public async Task<CommandResponse> Handle(GenreRemoveRequest request,
            CancellationToken cancellationToken)
        {
            // Get the Genre entity by ID from the Genres database table
            // and check whether it is null or not.
            var genreEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (genreEntity is null)
                return Error("Genre not found!");

            // Since the delete rule of the Genres and MovieGenres relation
            // in the database is Cascade, the relational MovieGenre entities
            // will be deleted automatically (not recommended).
            await DbRemoveAsync(genreEntity, cancellationToken);

            return Success(genreEntity.Id,
                $"{genreEntity.Name} genre deleted successfully.");
        }
    }
}
