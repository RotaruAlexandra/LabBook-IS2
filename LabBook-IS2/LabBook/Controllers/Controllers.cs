using LabBook.DTOs;
using LabBook.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;

namespace LabBook.Controllers;

public class CategoriesController(ICategoryService service) : CrudController<CategoryDto>(service, service);

public class EquipmentController(
    IEquipmentService service, IQueryService<LaboratoryDto> labs, IQueryService<CategoryDto> categories)
    : CrudController<EquipmentDto>(service, service)
{
    protected override async Task LoadLookupsAsync()
    {
        ViewBag.Labs = new SelectList(await labs.ListAsync(), "Id", "Name");
        ViewBag.Categories = new SelectList(await categories.ListAsync(), "Id", "Name");
    }
}

public class HomeController(IUpcomingReservationsQuery upcoming) : Controller
{
    public async Task<IActionResult> Index() => View(await upcoming.GetUpcomingAsync(10));
}

public class LaboratoriesController(ILaboratoryService service) : CrudController<LaboratoryDto>(service, service);

public class ReservationsController(
    IReservationService service, IReservationCancellation cancellation,
    IQueryService<EquipmentDto> equipment, IQueryService<UserDto> users)
    : CrudController<ReservationDto>(service, service)
{
    protected override async Task LoadLookupsAsync()
    {
        ViewBag.Equipment = new SelectList(await equipment.ListAsync(), "Id", "Label");
        ViewBag.Users = new SelectList(await users.ListAsync(), "Id", "FullName");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id) => Back(await cancellation.CancelAsync(id), "Rezervarea a fost anulată.");
}

public class UsersController(IUserService service) : CrudController<UserDto>(service, service);
