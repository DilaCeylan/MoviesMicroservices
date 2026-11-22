using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.APP.Features.Directors;
using Movies.APP.Features.Genres;

namespace Movies.APP.Features.Movies
{
    // Request properties are created according to the data that
    // will be retrieved from APIs.
    public class MovieQueryRequest : Record,
        IRequest<IQueryable<MovieQueryResponse>>
    {
    }

    // Response properties are created according to the data to be
    // presented in API responses.
    public class MovieQueryResponse : Record
    {
        // Copy all the non navigation properties from Movie entity.
        public string Name { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public decimal TotalRevenue { get; set; }

        public int DirectorId { get; set; }



        // Add the new properties ending with R declaring Response
        // for custom properties or formatted string value properties.
        public string ReleaseDateR { get; set; }

        public string TotalRevenueR { get; set; }

        // Way 1:
        // Property for the full name value of the related Director entity.
        public string DirectorNameR { get; set; }

        // Way 2:
        // Property for the mapped DirectorQueryResponse object
        // from the related Director entity.
        // Either Way 1, Way 2 or both can be used.
        public DirectorQueryResponse DirectorR { get; set; }

        // Way 1:
        // Property for the concatenated genre names
        // of related Genre entities.
        public string GenreNamesR { get; set; }

        // Way 2:
        // Property for the GenreQueryResponse objects projected
        // from the related Genre entities.
        // Either Way 1, Way 2 or both can be used.
        public List<GenreQueryResponse> GenresR { get; set; }
    }

    // MovieQueryHandler inherits the DbService class for Movie entity type,
    // therefore Movie entity database operations of the DbService
    // class can be used in this class.
    public class MovieQueryHandler : DbService<Movie>,
        IRequestHandler<MovieQueryRequest, IQueryable<MovieQueryResponse>>
    {
        // Constructor that passes the injected DbContext instance
        // to the DbService base class constructor.
        public MovieQueryHandler(DbContext db) : base(db)
        {
        }

        // Overrides the base virtual DbQuery method to include
        // Director, MovieGenre and Genre entities data to the query
        // and orders the query by Movie entity Name property ascending.
        protected override IQueryable<Movie> DbQuery()
        {
            // Relationships:
            // Movie <-> Director.
            // Movie <-> MovieGenres <-> Genres.
            return base.DbQuery()
                .Include(m => m.Director) // Include Director entities
                                          // from Movie entities.
                .Include(m => m.MovieGenres) // Include MovieGenre entities
                                             // from Movie entities.
                .ThenInclude(mg => mg.Genre) // Then include Genre entities
                                             // from MovieGenre entities.
                .OrderBy(m => m.Name);
            // m: Movie entity delegate, mg: MovieGenre entity delegate.
        }

        // Gets the updated query from the DbQuery method then projects
        // the Movie entities to movie query responses and returns the
        // MovieQueryResponse query.
        public Task<IQueryable<MovieQueryResponse>> Handle(
            MovieQueryRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(
                DbQuery().Select(m => new MovieQueryResponse
                {
                    // Map each Movie entity property to MovieQueryResponse property.
                    Id = m.Id,
                    Name = m.Name,
                    ReleaseDate = m.ReleaseDate,
                    TotalRevenue = m.TotalRevenue,
                    DirectorId = m.DirectorId,
                    // Way 1: Map primitive type data for basic information.
                    DirectorNameR = m.Director.FirstName + " " + m.Director.LastName,
                    // Way 2: Map complex type object for more information.
                    DirectorR = new DirectorQueryResponse
                    {
                        Id = m.Director.Id,
                        FirstName = m.Director.FirstName,
                        LastName = m.Director.LastName,
                        IsRetired = m.Director.IsRetired,
                        FullNameR = m.Director.FirstName + " " + m.Director.LastName,
                        IsRetiredR = m.Director.IsRetired ? "Yes" : "No"
                    },
                    // Way 1: Map primitive type data for basic information.
                    GenreNamesR = string.Join(", ", m.MovieGenres
                        .OrderBy(mg => mg.Genre.Name)
                        .Select(mg => mg.Genre.Name)),
                    // Way 2: Map complex type object for more information.
                    GenresR = m.MovieGenres.OrderBy(mg => mg.Genre.Name)
                        .Select(mg => new GenreQueryResponse
                        {
                            Id = mg.Genre.Id,
                            Name = mg.Genre.Name
                        }).ToList(),
                    // ToShortDateString returns the date in month/day/year
                    // format since Culture property has been assigned to
                    // "en-US" in the base abstract Service class.
                    ReleaseDateR = m.ReleaseDate.HasValue ?
                        m.ReleaseDate.Value.ToShortDateString() :
                        string.Empty,
                    // C: Currency format, 2: 2 decimals.
                    TotalRevenueR = m.TotalRevenue.ToString("C2")
                })); // m: Movie entity delegate, mg: MovieGenre entity delegate.
        }
    }
}
