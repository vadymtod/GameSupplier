using GameSupplier.Domain.Repositories;
using GameSupplier.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using SupplierEntity = GameSupplier.Domain.Entities.GameSupplier;

namespace GameSupplier.Infrastructure.Repositories;

public sealed class GameSupplierRepository : IGameSupplierRepository
{
    private readonly AppDbContext _context;

    public GameSupplierRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<SupplierEntity> Items, int TotalCount)> GetActiveAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (page <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page));
        }

        if (pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize));
        }

        var query = _context.GameSuppliers
            .AsNoTracking()
            .Where(s => s.IsActive);

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public Task<SupplierEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.GameSuppliers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task AddAsync(SupplierEntity supplier, CancellationToken cancellationToken = default)
    {
        await _context.GameSuppliers.AddAsync(supplier, cancellationToken);
    }

    public async Task UpdateAsync(SupplierEntity supplier, CancellationToken cancellationToken = default)
    {
        _context.GameSuppliers.Update(supplier);
    }

    public async Task DeleteAsync(SupplierEntity supplier, CancellationToken cancellationToken = default)
    {
        _context.GameSuppliers.Remove(supplier);
    }
}

