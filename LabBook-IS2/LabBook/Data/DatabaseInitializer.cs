using LabBook.Models.Entities;
using LabBook.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace LabBook.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LabBookDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();

        await db.Database.EnsureCreatedAsync();
        if (await db.Laboratories.AnyAsync()) return;

        var lab1 = new Laboratory { Name = "Laborator Electronică", Location = "Corp A, sala 112", Description = "Măsurători și prototipare." };
        var lab2 = new Laboratory { Name = "Laborator Robotică", Location = "Corp B, sala 204", Description = "Roboți și sisteme embedded." };
        var osc = new EquipmentCategory { Name = "Osciloscoape" };
        var print = new EquipmentCategory { Name = "Imprimante 3D" };
        var sbc = new EquipmentCategory { Name = "Plăci de dezvoltare" };

        var e1 = new Equipment { Name = "Osciloscop Rigol DS1054Z", InventoryNumber = "INV-001", Laboratory = lab1, Category = osc };
        var e2 = new Equipment { Name = "Osciloscop Tektronix TBS1052B", InventoryNumber = "INV-002", Laboratory = lab1, Category = osc, Status = EquipmentStatus.InMaintenance };
        var e3 = new Equipment { Name = "Prusa MK4", InventoryNumber = "INV-003", Laboratory = lab2, Category = print };
        var e4 = new Equipment { Name = "Jetson Nano", InventoryNumber = "INV-004", Laboratory = lab2, Category = sbc };
        var e5 = new Equipment { Name = "Raspberry Pi 4", InventoryNumber = "INV-005", Laboratory = lab2, Category = sbc, Status = EquipmentStatus.Retired };

        var u1 = new AppUser { FullName = "Ana Popescu", Email = "ana.popescu@student.upb.ro", Role = UserRole.Student };
        var u2 = new AppUser { FullName = "Mihai Ionescu", Email = "mihai.ionescu@student.upb.ro", Role = UserRole.Student };
        var u3 = new AppUser { FullName = "Conf. Elena Vasilescu", Email = "elena.vasilescu@upb.ro", Role = UserRole.Coordinator };
        var u4 = new AppUser { FullName = "Radu Admin", Email = "admin.lab@upb.ro", Role = UserRole.Admin };

        var day = clock.GetLocalNow().Date.AddDays(1);
        while (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) day = day.AddDays(1);

        db.AddRange(lab1, lab2, osc, print, sbc, e1, e2, e3, e4, e5, u1, u2, u3, u4,
            new Reservation { Equipment = e1, User = u1, StartTime = day.AddHours(9), EndTime = day.AddHours(12), Purpose = "Măsurători circuit de alimentare", ThesisTitle = "Sursă în comutație pentru IoT" },
            new Reservation { Equipment = e3, User = u2, StartTime = day.AddHours(13), EndTime = day.AddHours(17), Purpose = "Printare carcasă prototip", ThesisTitle = "Robot mobil autonom" });
        await db.SaveChangesAsync();
    }
}
