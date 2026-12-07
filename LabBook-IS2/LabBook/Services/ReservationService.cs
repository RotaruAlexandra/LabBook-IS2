using System.Linq.Expressions;
using LabBook.DTOs;
using LabBook.Helpers;
using LabBook.Models.Entities;
using LabBook.Models.Enums;
using LabBook.Repositories.Interfaces;
using LabBook.Services.Interfaces;

namespace LabBook.Services;

public class ReservationService(
    IReadRepository<Reservation> read, IWriteRepository<Reservation> write,
    IReadRepository<AppUser> users, IEnumerable<IReservationRule> rules, TimeProvider clock)
    : CrudService<Reservation, ReservationDto>(read, write), IReservationService
{
    protected override Expression<Func<Reservation, object>>[] Includes => [r => r.Equipment, r => r.User];

    protected override ReservationDto ToDto(Reservation r) => new()
    {
        Id = r.Id, EquipmentId = r.EquipmentId, UserId = r.UserId, StartTime = r.StartTime, EndTime = r.EndTime,
        Purpose = r.Purpose, ThesisTitle = r.ThesisTitle, Status = r.Status,
        EquipmentName = r.Equipment.Name, UserName = r.User.FullName
    };

    // Status nu se schimbă prin formular, ci doar prin CancelAsync.
    protected override void Apply(ReservationDto d, Reservation r)
    {
        r.EquipmentId = d.EquipmentId;
        r.UserId = d.UserId;
        r.StartTime = d.StartTime;
        r.EndTime = d.EndTime;
        r.Purpose = d.Purpose.Trim();
        r.ThesisTitle = d.ThesisTitle?.Trim();
    }

    protected override async Task<List<string>> ValidateAsync(ReservationDto d, int id)
    {
        var uid = d.UserId;
        var errors = new List<string>();
        if (!await users.AnyAsync(u => u.Id == uid)) errors.Add("Utilizatorul selectat nu există.");
        var request = new ReservationRequest(id, d.EquipmentId, d.StartTime, d.EndTime);
        foreach (var rule in rules)
        {
            var error = await rule.ValidateAsync(request);
            if (error is not null) errors.Add(error);
        }
        return errors;
    }

    public async Task<Result> CancelAsync(int id)
    {
        var r = await Read.GetByIdAsync(id);
        if (r is null) return Result.Fail("Rezervarea nu există.");
        if (r.Status == ReservationStatus.Cancelled) return Result.Fail("Rezervarea este deja anulată.");
        r.Status = ReservationStatus.Cancelled;
        await Write.SaveChangesAsync();
        return Result.Success;
    }

    public async Task<IReadOnlyList<ReservationDto>> GetUpcomingAsync(int count)
    {
        var now = clock.GetLocalNow().DateTime;
        var list = await Read.ListAsync(r => r.Status == ReservationStatus.Active && r.EndTime >= now, Includes);
        return list.OrderBy(r => r.StartTime).Take(count).Select(ToDto).ToList();
    }
}
