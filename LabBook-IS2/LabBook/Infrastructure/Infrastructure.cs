using LabBook.DTOs;
using LabBook.Data;
using LabBook.Repositories.Interfaces;
using LabBook.Repositories;
using LabBook.Services.Interfaces;
using LabBook.Services;
using Microsoft.EntityFrameworkCore;

namespace LabBook.Infrastructure;

public class ReservationOptions
{
    public int MaxDurationHours { get; set; } = 4;
    public int OpenHour { get; set; } = 8;
    public int CloseHour { get; set; } = 20;
    public int MaxAdvanceDays { get; set; } = 60;
}

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLabBook(this IServiceCollection s, IConfiguration config)
    {
        s.AddDbContext<LabBookDbContext>(o => o.UseNpgsql(config.GetConnectionString("Default")));
        s.Configure<ReservationOptions>(config.GetSection("Reservation"));
        s.AddSingleton(TimeProvider.System);

        s.AddScoped(typeof(IReadRepository<>), typeof(EfRepository<>));
        s.AddScoped(typeof(IWriteRepository<>), typeof(EfRepository<>));

        AddCrud<ILaboratoryService, LaboratoryService, LaboratoryDto>(s);
        AddCrud<ICategoryService, CategoryService, CategoryDto>(s);
        AddCrud<IEquipmentService, EquipmentService, EquipmentDto>(s);
        AddCrud<IUserService, UserService, UserDto>(s);
        AddCrud<IReservationService, ReservationService, ReservationDto>(s);
        s.AddScoped<IReservationCancellation>(sp => sp.GetRequiredService<IReservationService>());
        s.AddScoped<IUpcomingReservationsQuery>(sp => sp.GetRequiredService<IReservationService>());

        // Orice clasă IReservationRule din assembly se înregistrează singură (OCP).
        foreach (var t in typeof(IReservationRule).Assembly.GetTypes()
                     .Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IReservationRule).IsAssignableFrom(t)))
            s.AddScoped(typeof(IReservationRule), t);

        return s;
    }

    // Înregistrează serviciul și expune și interfața îngustă de citire (ISP).
    private static void AddCrud<TService, TImpl, TDto>(IServiceCollection s)
        where TService : class, IQueryService<TDto>
        where TImpl : class, TService
        where TDto : class
    {
        s.AddScoped<TService, TImpl>();
        s.AddScoped<IQueryService<TDto>>(sp => sp.GetRequiredService<TService>());
    }
}
