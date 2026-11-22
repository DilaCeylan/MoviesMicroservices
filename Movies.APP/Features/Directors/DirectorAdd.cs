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
    public class DirectorAddRequest : Record, IRequest<CommandResponse>
    {
        // Copy all the non navigation properties from Director entity.
        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(50, ErrorMessage = "{0} must be maximum {1} characters!")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(50, ErrorMessage = "{0} must be maximum {1} characters!")]
        public string LastName { get; set; }

        public bool IsRetired { get; set; }
    }

    // DirectorAddHandler class injects the DbContext instance for
    // querying and inserting a new director to the Directors database table.
    // The Handle method checks whether the director with the same trimmed
    // and case sensitive first and last names exists first.
    // If it doesn't exist, inserts the Director entity mapped from the
    // DirectorAddRequest instance to the Directors database table.
    public class DirectorAddHandler : DbService<Director>,
        IRequestHandler<DirectorAddRequest, CommandResponse>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public DirectorAddHandler(DbContext db) : base(db)
        {
        }

        // Inserts a new director to the Directors database table if a
        // director with the same first and last names doesn't exist.
        public async Task<CommandResponse> Handle(DirectorAddRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(directorEntity =>
                    directorEntity.FirstName == request.FirstName.Trim() &&
                    directorEntity.LastName == request.LastName.Trim(),
                        cancellationToken))
                return Error("Director with the same first and last name exists!");

            var directorEntity = new Director
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                IsRetired = request.IsRetired
            };
            await DbAddAsync(directorEntity, cancellationToken);

            // Entity's Id value will be updated by the database
            // after the insert operation.
            return Success(directorEntity.Id, "Director created successfully.");
        }
    }
}
