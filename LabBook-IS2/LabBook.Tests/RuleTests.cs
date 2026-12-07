using LabBook.Infrastructure;
using LabBook.Services.Interfaces;
using LabBook.Services.Rules;
using Microsoft.Extensions.Options;
using Xunit;

namespace LabBook.Tests;

public class RuleTests
{
    private static readonly IOptions<ReservationOptions> Opt = Options.Create(new ReservationOptions());

    // "Acum" fix: luni 2027-01-11 10:00
    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2027, 1, 11, 10, 0, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private static ReservationRequest Req(string start, string end) =>
        new(0, 1, DateTime.Parse(start), DateTime.Parse(end));

    [Theory]
    [InlineData("2027-01-12 09:00", "2027-01-12 13:00", true)]   // 4h
    [InlineData("2027-01-12 09:00", "2027-01-12 14:00", false)]  // 5h
    [InlineData("2027-01-12 09:00", "2027-01-12 09:00", false)]  // durată 0
    public async Task Duration(string s, string e, bool ok) =>
        Assert.Equal(ok, await new DurationRule(Opt).ValidateAsync(Req(s, e)) is null);

    [Theory]
    [InlineData("2027-01-12 08:00", "2027-01-12 12:00", true)]   // marți
    [InlineData("2027-01-16 09:00", "2027-01-16 11:00", false)]  // sâmbătă
    [InlineData("2027-01-12 07:00", "2027-01-12 09:00", false)]  // înainte de 08:00
    [InlineData("2027-01-12 17:00", "2027-01-12 21:00", false)]  // după 20:00
    [InlineData("2027-01-12 19:00", "2027-01-13 01:00", false)]  // alte zile
    public async Task WorkingHours(string s, string e, bool ok) =>
        Assert.Equal(ok, await new WorkingHoursRule(Opt).ValidateAsync(Req(s, e)) is null);

    [Theory]
    [InlineData("2027-01-11 09:00", false)]  // în trecut (acum = 10:00)
    [InlineData("2027-01-12 09:00", true)]
    [InlineData("2027-03-20 09:00", false)]  // > 60 de zile
    public async Task BookingWindow(string s, bool ok) =>
        Assert.Equal(ok, await new BookingWindowRule(Opt, new FixedClock()).ValidateAsync(Req(s, s)) is null);
}
