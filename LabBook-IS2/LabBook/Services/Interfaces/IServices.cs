using LabBook.DTOs;
using LabBook.Helpers;

namespace LabBook.Services.Interfaces;

/// <summary>Citire (Query).</summary>
public interface IQueryService<TDto> where TDto : class
{
    Task<IReadOnlyList<TDto>> ListAsync();
    Task<TDto?> GetAsync(int id);
}

/// <summary>Scriere (Command).</summary>
public interface ICommandService<TDto> where TDto : class
{
    Task<Result> CreateAsync(TDto dto);
    Task<Result> UpdateAsync(int id, TDto dto);
    Task<Result> DeleteAsync(int id);
}

public interface ILaboratoryService : IQueryService<LaboratoryDto>, ICommandService<LaboratoryDto> { }
public interface ICategoryService : IQueryService<CategoryDto>, ICommandService<CategoryDto> { }
public interface IEquipmentService : IQueryService<EquipmentDto>, ICommandService<EquipmentDto> { }
public interface IUserService : IQueryService<UserDto>, ICommandService<UserDto> { }

public record ReservationRequest(int ReservationId, int EquipmentId, DateTime Start, DateTime End);

/// <summary>O regulă nouă = o clasă nouă; ReservationService nu se modifică (OCP).</summary>
public interface IReservationRule
{
    /// <returns>mesajul de eroare sau null dacă regula e respectată</returns>
    Task<string?> ValidateAsync(ReservationRequest request);
}

public interface IReservationCancellation { Task<Result> CancelAsync(int id); }
public interface IUpcomingReservationsQuery { Task<IReadOnlyList<ReservationDto>> GetUpcomingAsync(int count); }

public interface IReservationService :
    IQueryService<ReservationDto>, ICommandService<ReservationDto>,
    IReservationCancellation, IUpcomingReservationsQuery { }
