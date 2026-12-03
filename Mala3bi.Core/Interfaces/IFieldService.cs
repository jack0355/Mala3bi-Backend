using Mala3bi.Core.DTOs;


namespace Mala3bi.Core.Interfaces;

public interface IFieldService
{
    Task<List<FieldSummaryDto>> GetFieldsAsync(DateOnly date, CancellationToken ct);
    Task<FieldDetailsDto?> GetFieldAsync(Guid id, CancellationToken ct);
    Task<FieldSlotsDto?>GetFreeSlotsAsync(Guid fieldId, DateOnly date, CancellationToken ct);
}