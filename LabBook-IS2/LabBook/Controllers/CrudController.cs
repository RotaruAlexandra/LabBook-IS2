using LabBook.Helpers;
using LabBook.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LabBook.Controllers;

/// <summary>Controler subțire: doar HTTP -> serviciu -> View. Fără logică de business sau acces la DB.</summary>
public abstract class CrudController<TDto>(IQueryService<TDto> query, ICommandService<TDto> command) : Controller
    where TDto : class, new()
{
    protected virtual Task LoadLookupsAsync() => Task.CompletedTask;

    protected IActionResult Back(Result r, string okMessage)
    {
        TempData[r.Ok ? "Success" : "Error"] = r.Ok ? okMessage : string.Join(" ", r.Errors);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Index() => View(await query.ListAsync());

    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync();
        return View("Form", new TDto());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Create(TDto dto) => Save(dto, null);

    public async Task<IActionResult> Edit(int id)
    {
        var dto = await query.GetAsync(id);
        if (dto is null) return NotFound();
        await LoadLookupsAsync();
        return View("Form", dto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(int id, TDto dto) => Save(dto, id);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) => Back(await command.DeleteAsync(id), "Înregistrarea a fost ștearsă.");

    private async Task<IActionResult> Save(TDto dto, int? id)
    {
        if (ModelState.IsValid)
        {
            var r = id is null ? await command.CreateAsync(dto) : await command.UpdateAsync(id.Value, dto);
            if (r.Ok) return Back(r, "Înregistrarea a fost salvată.");
            foreach (var e in r.Errors) ModelState.AddModelError("", e);
        }
        await LoadLookupsAsync();
        return View("Form", dto);
    }
}
