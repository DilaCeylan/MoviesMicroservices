using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Movies.APP.Domain;

namespace Movies.APP.Features.Directors
{
    // Request properties are created according to the data that
    // will be retrieved from APIs.
    public class DirectorUpdateRequest : Record, IRequest<CommandResponse>
    {
        // Copy all the non navigation properties from Director entity.
        [Required, StringLength(50)]
        public string FirstName { get; set; }

        [Required, StringLength(50)]
        public string LastName { get; set; }

        public bool IsRetired { get; set; }
    }

    // DirectorUpdateHandler class injects the DbContext instance for
    // querying and updating an existing director in the Directors database
    // table.
    public class DirectorUpdateHandler : DbService<Director>,
        IRequestHandler<DirectorUpdateRequest, CommandResponse>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public DirectorUpdateHandler(DbContext db) : base(db)
        {
        }

        // Updates an existing director in the Directors database table if a
        // director with the same first and last names other than the
        // director request record doesn't exist.
        public async Task<CommandResponse> Handle(DirectorUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(directorEntity => directorEntity.Id != request.Id &&
                    directorEntity.FirstName == request.FirstName.Trim() &&
                    directorEntity.LastName == request.LastName.Trim(),
                        cancellationToken))
                return Error("Director with the same first and last name exists!");

            // Get the Director entity by ID from the Directors database table
            // and check whether it is null or not.
            var directorEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (directorEntity is null)
                return Error("Director not found!");

            directorEntity.FirstName = request.FirstName.Trim();
            directorEntity.LastName = request.LastName.Trim();
            directorEntity.IsRetired = request.IsRetired;
            await DbUpdateAsync(directorEntity, cancellationToken);

            return Success(directorEntity.Id, "Director updated successfully.");
        }
    }
}
