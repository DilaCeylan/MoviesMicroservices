using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;

namespace Movies.APP.Features.Directors
{
    // Delete operation will be performed by the Id property inherited
    // from the Record base class. Therefore, no additional properties
    // are needed to be defined.
    public class DirectorRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    // DirectorRemoveHandler class injects the DbContext instance for
    // querying and deleting an existing director in the Directors database
    // table.
    // If found, first checks if there are any related Movies and
    // if none, deletes the Director entity from the Directors database table.
    public class DirectorRemoveHandler : DbService<Director>,
        IRequestHandler<DirectorRemoveRequest, CommandResponse>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public DirectorRemoveHandler(DbContext db) : base(db)
        {
        }

        // Override the DbQuery method to include the related Movies
        // to the Director entity query.
        protected override IQueryable<Director> DbQuery()
        {
            return base.DbQuery().Include(directorEntity => directorEntity.Movies);
        }

        // Deletes an existing director from the Directors database table if
        // it is found by request's ID and it has no related movies.
        public async Task<CommandResponse> Handle(DirectorRemoveRequest request,
            CancellationToken cancellationToken)
        {
            // Get the Director entity by ID from the Directors database table
            // and check whether it is null or not.
            var directorEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (directorEntity is null)
                return Error("Director not found!");

            // Check if there are any related Movies for the Director entity.
            if (directorEntity.Movies.Any())
                return Error("Director has relational movies!");

            await DbRemoveAsync(directorEntity, cancellationToken);

            return Success(directorEntity.Id, "Director deleted successfully.");
        }
    }
}
