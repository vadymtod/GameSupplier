using GameSupplier.Domain.Entities;
using GameSupplier.Domain.Repositories;
using GameSupplier.Infrastructure.Data;
using GameSupplier.Models.Suppliers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using GameSupplierEntity = GameSupplier.Domain.Entities.GameSupplier;

namespace GameSupplier.Controllers.Admin;

/// <summary>
/// Provides administrative endpoints for managing game suppliers.
/// Allows creating, updating, retrieving and deleting suppliers.
/// </summary>
[ApiController]
[Route("api/admin/suppliers")]
[Authorize(Roles = "Admin")]
public sealed class SuppliersController : ControllerBase
{
    private readonly IGameSupplierRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public SuppliersController(IGameSupplierRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Retrieves a supplier by its unique identifier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the supplier.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to monitor for cancellation requests.
    /// </param>
    /// <returns>
    /// Returns the supplier if found.
    /// </returns>
    [HttpGet("{id:guid}", Name = "GetSupplierById")]
    [ProducesResponseType(typeof(SupplierResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SupplierResponse>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var supplier = await _repository.GetByIdAsync(id, cancellationToken);
        if (supplier is null)
        {
            return NotFound();
        }

        return Ok(ToResponse(supplier));
    }

    /// <summary>
    /// Creates a new supplier.
    /// </summary>
    /// <param name="request">
    /// The data required to create a new supplier.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to monitor for cancellation requests.
    /// </param>
    /// <returns>
    /// Returns the created supplier.
    /// </returns>
    [HttpPost]
    [ProducesResponseType(typeof(SupplierResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SupplierResponse>> Create(
        [FromBody] CreateSupplierRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var supplier = new GameSupplierEntity(
            request.Name,
            request.WebsiteUrl,
            request.IsActive);

        await _repository.AddAsync(supplier, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = ToResponse(supplier);

        return CreatedAtRoute("GetSupplierById", new { id = supplier.Id }, response);
    }

    /// <summary>
    /// Updates an existing supplier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the supplier to update.
    /// </param>
    /// <param name="request">
    /// The updated supplier data.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to monitor for cancellation requests.
    /// </param>
    /// <returns>
    /// Returns the updated supplier.
    /// </returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(SupplierResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SupplierResponse>> Update(
        Guid id,
        [FromBody] UpdateSupplierRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var supplier = await _repository.GetByIdAsync(id, cancellationToken);
        if (supplier is null)
        {
            return NotFound();
        }

        supplier.Update(request.Name, request.WebsiteUrl, request.IsActive);

        await _repository.UpdateAsync(supplier, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ToResponse(supplier));
    }

    /// <summary>
    /// Deletes a supplier by its unique identifier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the supplier to delete.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to monitor for cancellation requests.
    /// </param>
    /// <returns>
    /// Returns 204 No Content if deletion was successful.
    /// </returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        var supplier = await _repository.GetByIdAsync(id, cancellationToken);
        if (supplier is null)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(supplier, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Maps a <see cref="GameSupplier"/> domain entity to a <see cref="SupplierResponse"/> DTO.
    /// </summary>
    /// <param name="supplier">
    /// The supplier domain entity.
    /// </param>
    /// <returns>
    /// A response model representing the supplier.
    /// </returns>
    private static SupplierResponse ToResponse(GameSupplierEntity supplier) =>
        new(
            supplier.Id,
            supplier.Name,
            supplier.WebsiteUrl,
            supplier.IsActive,
            supplier.CreatedAt,
            supplier.UpdatedAt);
}

