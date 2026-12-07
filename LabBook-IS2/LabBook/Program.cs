using LabBook.Data;
using LabBook.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
// Mesajele de validare sunt în română și explicite; fără [Required] implicit pe câmpurile de afișare din DTO.
builder.Services.AddControllersWithViews(o => o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddLabBook(builder.Configuration);

var app = builder.Build();
await DatabaseInitializer.InitializeAsync(app.Services);

app.UseRouting();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
