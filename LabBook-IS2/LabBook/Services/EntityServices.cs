using System.Linq.Expressions;
using LabBook.DTOs;
using LabBook.Models.Entities;
using LabBook.Repositories.Interfaces;
using LabBook.Services.Interfaces;

namespace LabBook.Services;

public class CategoryService(IReadRepository<EquipmentCategory> read, IWriteRepository<EquipmentCategory> write, IReadRepository<Equipment> equipment)
    : CrudService<EquipmentCategory, CategoryDto>(read, write), ICategoryService
{
    protected override CategoryDto ToDto(EquipmentCategory e) => new() { Id = e.Id, Name = e.Name };
    protected override void Apply(CategoryDto d, EquipmentCategory e) => e.Name = d.Name.Trim();

    protected override async Task<List<string>> ValidateAsync(CategoryDto d, int id)
    {
        var name = d.Name.Trim();
        return await Read.AnyAsync(x => x.Name == name && x.Id != id) ? ["Există deja o categorie cu acest nume."] : [];
    }

    protected override async Task<string?> DeleteBlockerAsync(int id) =>
        await equipment.AnyAsync(x => x.CategoryId == id)
            ? "Categoria nu poate fi ștearsă: are echipamente asociate." : null;
}

public class EquipmentService(
    IReadRepository<Equipment> read, IWriteRepository<Equipment> write,
    IReadRepository<Laboratory> labs, IReadRepository<EquipmentCategory> categories,
    IReadRepository<Reservation> reservations)
    : CrudService<Equipment, EquipmentDto>(read, write), IEquipmentService
{
    protected override Expression<Func<Equipment, object>>[] Includes => [e => e.Laboratory, e => e.Category];

    protected override EquipmentDto ToDto(Equipment e) => new()
    {
        Id = e.Id, Name = e.Name, InventoryNumber = e.InventoryNumber, Description = e.Description, Status = e.Status,
        LaboratoryId = e.LaboratoryId, CategoryId = e.CategoryId,
        LaboratoryName = e.Laboratory.Name, CategoryName = e.Category.Name
    };

    protected override void Apply(EquipmentDto d, Equipment e)
    {
        e.Name = d.Name.Trim();
        e.InventoryNumber = d.InventoryNumber.Trim();
        e.Description = d.Description?.Trim();
        e.Status = d.Status;
        e.LaboratoryId = d.LaboratoryId;
        e.CategoryId = d.CategoryId;
    }

    protected override async Task<List<string>> ValidateAsync(EquipmentDto d, int id)
    {
        var (inv, labId, catId) = (d.InventoryNumber.Trim(), d.LaboratoryId, d.CategoryId);
        var errors = new List<string>();
        if (await Read.AnyAsync(x => x.InventoryNumber == inv && x.Id != id)) errors.Add("Numărul de inventar există deja.");
        if (!await labs.AnyAsync(x => x.Id == labId)) errors.Add("Laboratorul selectat nu există.");
        if (!await categories.AnyAsync(x => x.Id == catId)) errors.Add("Categoria selectată nu există.");
        return errors;
    }

    protected override async Task<string?> DeleteBlockerAsync(int id) =>
        await reservations.AnyAsync(x => x.EquipmentId == id)
            ? "Echipamentul nu poate fi șters: are rezervări asociate." : null;
}

public class LaboratoryService(IReadRepository<Laboratory> read, IWriteRepository<Laboratory> write, IReadRepository<Equipment> equipment)
    : CrudService<Laboratory, LaboratoryDto>(read, write), ILaboratoryService
{
    protected override LaboratoryDto ToDto(Laboratory e) =>
        new() { Id = e.Id, Name = e.Name, Location = e.Location, Description = e.Description };

    protected override void Apply(LaboratoryDto d, Laboratory e)
    {
        e.Name = d.Name.Trim();
        e.Location = d.Location.Trim();
        e.Description = d.Description?.Trim();
    }

    protected override async Task<string?> DeleteBlockerAsync(int id) =>
        await equipment.AnyAsync(x => x.LaboratoryId == id)
            ? "Laboratorul nu poate fi șters: are echipamente asociate." : null;
}

public class UserService(IReadRepository<AppUser> read, IWriteRepository<AppUser> write, IReadRepository<Reservation> reservations)
    : CrudService<AppUser, UserDto>(read, write), IUserService
{
    protected override UserDto ToDto(AppUser e) => new() { Id = e.Id, FullName = e.FullName, Email = e.Email, Role = e.Role };

    protected override void Apply(UserDto d, AppUser e)
    {
        e.FullName = d.FullName.Trim();
        e.Email = d.Email.Trim();
        e.Role = d.Role;
    }

    protected override async Task<List<string>> ValidateAsync(UserDto d, int id)
    {
        var email = d.Email.Trim();
        return await Read.AnyAsync(x => x.Email == email && x.Id != id) ? ["Există deja un utilizator cu acest email."] : [];
    }

    protected override async Task<string?> DeleteBlockerAsync(int id) =>
        await reservations.AnyAsync(x => x.UserId == id)
            ? "Utilizatorul nu poate fi șters: are rezervări asociate." : null;
}
