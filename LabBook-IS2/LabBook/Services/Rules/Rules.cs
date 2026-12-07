using LabBook.Helpers;
using LabBook.Infrastructure;
using LabBook.Models.Entities;
using LabBook.Models.Enums;
using LabBook.Repositories.Interfaces;
using LabBook.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace LabBook.Services.Rules;

public class BookingWindowRule(IOptions<ReservationOptions> options, TimeProvider clock) : IReservationRule
{
    public Task<string?> ValidateAsync(ReservationRequest r)
    {
        var now = clock.GetLocalNow().DateTime;
        var days = options.Value.MaxAdvanceDays;
        string? err = null;
        if (r.Start < now) err = "Rezervarea nu poate fi în trecut.";
        else if (r.Start > now.AddDays(days)) err = $"Rezervările se pot face cu cel mult {days} de zile înainte.";
        return Task.FromResult(err);
    }
}

public class DurationRule(IOptions<ReservationOptions> options) : IReservationRule
{
    public Task<string?> ValidateAsync(ReservationRequest r)
    {
        var max = options.Value.MaxDurationHours;
        string? err = null;
        if (r.End <= r.Start) err = "Sfârșitul rezervării trebuie să fie după început.";
        else if ((r.End - r.Start).TotalHours > max) err = $"Durata maximă a unei rezervări este de {max} ore.";
        return Task.FromResult(err);
    }
}

public class EquipmentAvailableRule(IReadRepository<Equipment> equipment) : IReservationRule
{
    public async Task<string?> ValidateAsync(ReservationRequest r)
    {
        var e = await equipment.GetByIdAsync(r.EquipmentId);
        if (e is null) return "Echipamentul selectat nu există.";
        return e.Status == EquipmentStatus.Available ? null
            : $"Echipamentul nu poate fi rezervat (stare: {e.Status.DisplayName()}).";
    }
}

public class NoOverlapRule(IReadRepository<Reservation> reservations) : IReservationRule
{
    public async Task<string?> ValidateAsync(ReservationRequest r)
    {
        var (eqId, start, end, self) = (r.EquipmentId, r.Start, r.End, r.ReservationId);
        var overlap = await reservations.AnyAsync(x => x.EquipmentId == eqId && x.Status == ReservationStatus.Active
            && x.Id != self && x.StartTime < end && x.EndTime > start);
        return overlap ? "Echipamentul este deja rezervat în intervalul ales." : null;
    }
}

public class WorkingHoursRule(IOptions<ReservationOptions> options) : IReservationRule
{
    public Task<string?> ValidateAsync(ReservationRequest r)
    {
        var o = options.Value;
        string? err = null;
        if (r.Start.Date != r.End.Date) err = "Rezervarea trebuie să înceapă și să se termine în aceeași zi.";
        else if (r.Start.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) err = "Rezervările sunt permise doar în zilele lucrătoare.";
        else if (r.Start.TimeOfDay < TimeSpan.FromHours(o.OpenHour) || r.End.TimeOfDay > TimeSpan.FromHours(o.CloseHour))
            err = $"Rezervările se fac între {o.OpenHour:00}:00 și {o.CloseHour:00}:00.";
        return Task.FromResult(err);
    }
}
