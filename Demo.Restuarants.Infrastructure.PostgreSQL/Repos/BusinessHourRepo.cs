using Demo.Restuarants.Infrastructure.PostgreSQL.Constants;
using Demo.Restuarants.Infrastructure.PostgreSQL.Entities;
using Demo.Restuarants.Infrastructure.PostgreSQL.Extensions;
using Demo.Restuarants.Infrastructure.PostgreSQL.Interfaces;
using Demo.Restuarants.Shared.Models;
using Microsoft.Extensions.Logging;

namespace Demo.Restuarants.Infrastructure.PostgreSQL.Repos;

public class BusinessHourRepo
(
    ILogger<BusinessHourRepo> logger,
    ISqlRepo<RestuarantDbContext, BusinessHourEntity> sqlRepo
) : IBusinessHourRepo
{
    private readonly ILogger<BusinessHourRepo> _logger = logger;
    private readonly ISqlRepo<RestuarantDbContext, BusinessHourEntity> _sqlRepo = sqlRepo;

    /// <summary>
    /// List business hours for a restuarant
    /// </summary>
    /// <param name="restuarantId">Unique Identifier for a restuarant</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Collection of business hours for the restuarant matching <paramref name="restuarantId"/></returns>
    public async Task<List<RestuarantBusinessHourBO>> ListBusinessHoursAsync(string restuarantId, CancellationToken cancellationToken)
    {
        IQueryable<BusinessHourEntity> query = _sqlRepo.QueryBase;

        query = query.Where(r => r.RestuarantId.Equals(restuarantId));

        var results = await _sqlRepo.QueryAsync(query, cancellationToken);
        return [.. results.Select(r => r.ToRestuarantBusinessHourBO())];
    }

    /// <summary>
    /// Get business hour for a restuarant by id
    /// </summary>
    /// <param name="restuarantId">Unique Identifier for a restuarant</param>
    /// <param name="businessHourId">Unique Identifier for a restuarant business hour record</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Business hour for the restuarant matching <paramref name="restuarantId"/> and <paramref name="businessHourId"/> if not <see langword="null"/></returns>
    public async Task<RestuarantBusinessHourBO?> GetBusinessHourAsync(string restuarantId, string businessHourId, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Finding restuarant business hour by id");
        
        BusinessHourEntity? entity = await _sqlRepo.GetAsync
        (
            businessHourId,
            cancellationToken,
            query => query.Where(_ => _.RestuarantId.Equals(restuarantId))
        );
        return entity?.ToRestuarantBusinessHourBO();
    }

    /// <summary>
    /// Add a new business hour entry to a restuarant
    /// </summary>
    /// <param name="businessHour">Restuarant business hour properties and data</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Business hour object updated with the new id</returns>
    public async Task<RestuarantBusinessHourBO> AddBusinessHourAsync(RestuarantBusinessHourBO businessHour, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Adding new restuarant business hour");

        BusinessHourEntity entity = await _sqlRepo.CreateAsync(businessHour.ToBusinessHourEntity(), cancellationToken);
        return entity.ToRestuarantBusinessHourBO();
    }

    /// <summary>
    /// Add many new business hour entries to a restuarant
    /// </summary>
    /// <param name="businessHours">Collection of restuarant business hour requests</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Create results for the transaction</returns>
    public async Task<TransactionResult> AddManyBusinessHoursAsync(RestuarantBusinessHourBO[] businessHours, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Adding new restuarant business hours");

        BusinessHourEntity[] entities = [.. businessHours.Select(_ => _.ToBusinessHourEntity())];
        return await _sqlRepo.CreateManyAsync(entities, cancellationToken);
    }

    /// <summary>
    /// Updates a business hour entry for a restuarant
    /// </summary>
    /// <param name="restuarantId">Id of the Restuarant to add the business hour record to.</param>
    /// <param name="businessHourId">Unique Identifier for a restuarant business hour</param>
    /// <param name="request">Restuarant business hour properties and data to update</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Results of the update transaction</returns>
    public async Task<TransactionResult> UpdateBusinessHourAsync(string restuarantId, string businessHourId, UpdateBusinessHourRequestBO request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("updating restuarant business hour");

        BusinessHourEntity? entity = await _sqlRepo.GetAsync(businessHourId, cancellationToken);
        if (entity is null)
        {
            return new TransactionResult(DatabaseConstants.Updated);
        }

        if (request.DayOfWeek is not null)
        {
            entity.DayOfWeek = request.DayOfWeek.Value.ToString();
        }

        if (request.OpenTime is not null)
        {
            entity.OpenTime = request.OpenTime.Value.ToString();
        }

        if (request.CloseTime is not null)
        {
            entity.CloseTime = request.CloseTime.Value.ToString();
        }

        return await _sqlRepo.UpdateAsync(businessHourId, entity, cancellationToken);
    }

    /// <summary>
    /// Removes a business hour entry from a restuarant
    /// </summary>
    /// <param name="restuarantId">Id of the Restuarant to add the business hour record to.</param>
    /// <param name="businessHourId">Unique Identifier for a restuarant business hour</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Results of the update transaction</returns>
    public async Task<TransactionResult> RemoveBusinessHourAsync(string restuarantId, string businessHourId, CancellationToken cancellationToken)
    {
        _logger.LogInformation("removing restuarant business hour");

        return await _sqlRepo.RemoveAsync(businessHourId, cancellationToken);
    }
}
