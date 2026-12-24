using Demo.Restuarants.Infrastructure.PostgreSQL.Constants;
using Demo.Restuarants.Infrastructure.PostgreSQL.Entities;
using Demo.Restuarants.Infrastructure.PostgreSQL.Extensions;
using Demo.Restuarants.Infrastructure.PostgreSQL.Interfaces;
using Demo.Restuarants.Shared.Models;
using Demo.Restuarants.Shared.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Demo.Restuarants.Infrastructure.PostgreSQL.Repos;

public class RestuarantRepo
(
    ILogger<RestuarantRepo> logger,
    ISqlRepo<RestuarantDbContext, RestuarantEntity> sqlRepo
) : IRestuarantRepo
{
    private readonly ILogger<RestuarantRepo> _logger = logger;
    private readonly ISqlRepo<RestuarantDbContext, RestuarantEntity> _sqlRepo = sqlRepo;

    /// <summary>
    /// Query restuarants
    /// </summary>
    /// <param name="queryParameters">Optional - Query parameters to filter restuarants</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Collection of available restuarant records.  Returns empty list if there are no records found matching criteria</returns>
    public async Task<PaginationResponse<RestuarantBO>> QueryRestuarantsAsync(FilterQueryParametersBO queryParameters, CancellationToken cancellationToken)
    {
        IQueryable<RestuarantEntity> query = _sqlRepo.QueryBase;

        if (queryParameters.Names?.Length > 0)
        {
            var patterns = queryParameters.Names
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => StringHelpers.FormatForILike(n))
                .ToArray();

            query = query.Where(r => patterns.Any(p => EF.Functions.ILike(r.Name, p, StringHelpers.DefaultILikeEscape)));
        }

        if (!string.IsNullOrWhiteSpace(queryParameters.CuisineType))
        {
            string pattern = StringHelpers.FormatForILike(queryParameters.CuisineType);
            query = query.Where(r => EF.Functions.ILike(r.CuisineType, pattern, StringHelpers.DefaultILikeEscape));
        }

        var results = await _sqlRepo.QueryAsync(query, queryParameters, cancellationToken);
        return new PaginationResponse<RestuarantBO>([.. results.Data.Select(_ => _.ToRestuarantBO())], results.MetaData);
    }

    /// <summary>
    /// Get restuarant by id
    /// </summary>
    /// <param name="id">Id of the restuarant</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Restuarant if not <see langword="null"/></returns>
    public async Task<RestuarantBO?> GetRestuarantAsync(string id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting restuarant");
        RestuarantEntity? entity = await _sqlRepo.GetAsync(id, cancellationToken);
        return entity?.ToRestuarantBO();
    }

    /// <summary>
    /// Creates a new Restuarant
    /// </summary>
    /// <param name="restuarant">Restuarant properties and data</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Restuarant object updated with the new id</returns>
    public async Task<RestuarantBO> CreateRestuarantAsync(RestuarantBO restuarant, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Adding new restuarant");
        RestuarantEntity entity = await _sqlRepo.CreateAsync(restuarant.ToRestuarantEntity(), cancellationToken);
        return entity.ToRestuarantBO();
    }

    /// <summary>
    /// Create many new Restuarants
    /// </summary>
    /// <param name="restuarants">Collection of new restuarants</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Create results for the transaction</returns>
    public async Task<TransactionResult> CreateManyRestuarantsAsync(RestuarantBO[] restuarants, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Adding new restuarants");
        RestuarantEntity[] entities = [.. restuarants.Select(_ => _.ToRestuarantEntity())];
        return await _sqlRepo.CreateManyAsync(entities, cancellationToken);
    }

    /// <summary>
    /// Update an existing restuarant
    /// </summary>
    /// <param name="id">Id of the restuarant</param>
    /// <param name="request">Restuarant properties to update</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Results for the transaction</returns>
    public async Task<TransactionResult> UpdateRestuarantAsync(string id, UpdateRestuarantRequestBO request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating restuarant");

        RestuarantEntity? entity = await _sqlRepo.GetAsync(id, cancellationToken);
        if (entity is null)
        {
            return new TransactionResult(DatabaseConstants.Updated);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            entity.Name = request.Name;
        }

        if (!string.IsNullOrWhiteSpace(request.CuisineType))
        {
            entity.CuisineType = request.CuisineType;
        }

        if (request.Website is not null)
        {
            entity.Website = request.Website.ToString();
        }

        if (!string.IsNullOrWhiteSpace(request.Phone))
        {
            entity.Phone = request.Phone;
        }

        if (request.Address is not null)
        {
            if (!string.IsNullOrWhiteSpace(request.Address.Street))
            {
                entity.Street = request.Address.Street;
            }

            if (!string.IsNullOrWhiteSpace(request.Address.City))
            {
                entity.City = request.Address.City;
            }

            if (!string.IsNullOrWhiteSpace(request.Address.State))
            {
                entity.State = request.Address.State;
            }

            if (!string.IsNullOrWhiteSpace(request.Address.Country))
            {
                entity.Country = request.Address.Country;
            }

            if (!string.IsNullOrWhiteSpace(request.Address.ZipCode))
            {
                entity.ZipCode = request.Address.ZipCode;
            }
        }

        return await _sqlRepo.UpdateAsync(id, entity, cancellationToken);
    }

    /// <summary>
    /// Update the location an existing restuarant
    /// </summary>
    /// <param name="id">Id of the restuarant</param>
    /// <param name="request">Restuarant location properties to update</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Results for the transaction</returns>
    public async Task<TransactionResult> UpdateRestuarantLocationAsync(string id, UpdateLocationRequestBO request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating restuarant location");

        RestuarantEntity? entity = await _sqlRepo.GetAsync(id, cancellationToken);
        if (entity is null)
        {
            return new TransactionResult(DatabaseConstants.Updated);
        }

        if (!string.IsNullOrWhiteSpace(request.Street))
        {
            entity.Street = request.Street;
        }

        if (!string.IsNullOrWhiteSpace(request.City))
        {
            entity.City = request.City;
        }

        if (!string.IsNullOrWhiteSpace(request.State))
        {
            entity.State = request.State;
        }

        if (!string.IsNullOrWhiteSpace(request.Country))
        {
            entity.Country = request.Country;
        }

        if (!string.IsNullOrWhiteSpace(request.ZipCode))
        {
            entity.ZipCode = request.ZipCode;
        }

        return await _sqlRepo.UpdateAsync(id, entity, cancellationToken);
    }

    /// <summary>
    /// Removes a restuarant from the database
    /// </summary>
    /// <param name="id">Id of the restuarant</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Results for the transaction</returns>
    public async Task<TransactionResult> RemoveRestuarantAsync(string id, CancellationToken cancellationToken)
    {
        return await _sqlRepo.RemoveAsync(id, cancellationToken);
    }
}
