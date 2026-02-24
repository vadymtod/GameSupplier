using GameSupplier.Domain.Repositories;
using GameSupplier.Models;
using GameSupplier.Models.Suppliers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameSupplier.Controllers.Public;

/// <summary>
/// Provides public endpoints for retrieving active game suppliers.
/// </summary>
[ApiController]
[Route("api/public/suppliers")]
[AllowAnonymous]
public sealed class SuppliersController : ControllerBase
{
    private readonly IGameSupplierRepository _repository;

    public SuppliersController(IGameSupplierRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Retrieves a paginated list of active suppliers.
    /// </summary>
    /// <param name="page">
    /// The page number to retrieve. Must be greater than or equal to 1. Default value is 1.
    /// </param>
    /// <param name="pageSize">
    /// The number of items per page. Must be between 1 and 100. Default value is 20.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to monitor for cancellation requests.
    /// </param>
    /// <returns>
    /// Returns a paginated result containing active suppliers.
    /// </returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<SupplierResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<SupplierResponse>>> GetActiveSuppliers(
     [FromQuery] PaginationRequest request,
     CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var (items, totalCount) = await _repository.GetActiveAsync(request.Page, request.PageSize, cancellationToken);

        var response = new PagedResult<SupplierResponse>
        {
            Items = items
                .Select(s => new SupplierResponse(
                    s.Id,
                    s.Name,
                    s.WebsiteUrl,
                    s.IsActive,
                    s.CreatedAt,
                    s.UpdatedAt))
                .ToList(),
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };

        return Ok(response);
    }
}

