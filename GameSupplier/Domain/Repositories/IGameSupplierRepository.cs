using SupplierEntity = GameSupplier.Domain.Entities.GameSupplier;

namespace GameSupplier.Domain.Repositories;

public interface IGameSupplierRepository
{
    Task<(IReadOnlyList<SupplierEntity> Items, int TotalCount)> GetActiveAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<SupplierEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(SupplierEntity supplier, CancellationToken cancellationToken = default);

    Task UpdateAsync(SupplierEntity supplier, CancellationToken cancellationToken = default);

    Task DeleteAsync(SupplierEntity supplier, CancellationToken cancellationToken = default);
}

