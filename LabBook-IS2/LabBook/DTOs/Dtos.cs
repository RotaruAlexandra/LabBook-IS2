using System.ComponentModel.DataAnnotations;
using LabBook.Models.Enums;

namespace LabBook.DTOs;

public class CategoryDto
{
    public int Id { get; set; }
    [Display(Name = "Nume"), Required(ErrorMessage = "Numele este obligatoriu."), StringLength(100)]
    public string Name { get; set; } = "";
}

public class EquipmentDto
{
    public int Id { get; set; }
    [Display(Name = "Nume"), Required(ErrorMessage = "Numele este obligatoriu."), StringLength(100)]
    public string Name { get; set; } = "";
    [Display(Name = "Număr de inventar"), Required(ErrorMessage = "Numărul de inventar este obligatoriu."), StringLength(50)]
    public string InventoryNumber { get; set; } = "";
    [Display(Name = "Descriere"), StringLength(500)]
    public string? Description { get; set; }
    [Display(Name = "Stare")]
    public EquipmentStatus Status { get; set; } = EquipmentStatus.Available;
    [Display(Name = "Laborator"), Range(1, int.MaxValue, ErrorMessage = "Selectați laboratorul.")]
    public int LaboratoryId { get; set; }
    [Display(Name = "Categorie"), Range(1, int.MaxValue, ErrorMessage = "Selectați categoria.")]
    public int CategoryId { get; set; }

    // doar pentru afișare
    public string? LaboratoryName { get; set; }
    public string? CategoryName { get; set; }
    public string Label => $"{Name} ({InventoryNumber})";
}

public class LaboratoryDto
{
    public int Id { get; set; }
    [Display(Name = "Nume"), Required(ErrorMessage = "Numele este obligatoriu."), StringLength(100)]
    public string Name { get; set; } = "";
    [Display(Name = "Locație"), Required(ErrorMessage = "Locația este obligatorie."), StringLength(100)]
    public string Location { get; set; } = "";
    [Display(Name = "Descriere"), StringLength(500)]
    public string? Description { get; set; }
}

public class ReservationDto
{
    public int Id { get; set; }
    [Display(Name = "Echipament"), Range(1, int.MaxValue, ErrorMessage = "Selectați echipamentul.")]
    public int EquipmentId { get; set; }
    [Display(Name = "Utilizator"), Range(1, int.MaxValue, ErrorMessage = "Selectați utilizatorul.")]
    public int UserId { get; set; }
    [Display(Name = "Început")]
    public DateTime StartTime { get; set; } = DateTime.Today.AddHours(9);
    [Display(Name = "Sfârșit")]
    public DateTime EndTime { get; set; } = DateTime.Today.AddHours(11);
    [Display(Name = "Scop"), Required(ErrorMessage = "Scopul este obligatoriu."), StringLength(300)]
    public string Purpose { get; set; } = "";
    [Display(Name = "Titlul lucrării de licență"), StringLength(300)]
    public string? ThesisTitle { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Active;

    // doar pentru afișare
    public string? EquipmentName { get; set; }
    public string? UserName { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    [Display(Name = "Nume complet"), Required(ErrorMessage = "Numele este obligatoriu."), StringLength(100)]
    public string FullName { get; set; } = "";
    [Display(Name = "Email"), Required(ErrorMessage = "Emailul este obligatoriu."), EmailAddress(ErrorMessage = "Email invalid."), StringLength(150)]
    public string Email { get; set; } = "";
    [Display(Name = "Rol")]
    public UserRole Role { get; set; } = UserRole.Student;
}
