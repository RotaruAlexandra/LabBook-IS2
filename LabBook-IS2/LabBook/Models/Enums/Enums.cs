using System.ComponentModel.DataAnnotations;

namespace LabBook.Models.Enums;

public enum EquipmentStatus
{
    [Display(Name = "Disponibil")] Available,
    [Display(Name = "În mentenanță")] InMaintenance,
    [Display(Name = "Retras")] Retired
}

public enum UserRole
{
    [Display(Name = "Student")] Student,
    [Display(Name = "Coordonator")] Coordinator,
    [Display(Name = "Administrator laborator")] Admin
}

public enum ReservationStatus
{
    [Display(Name = "Activă")] Active,
    [Display(Name = "Anulată")] Cancelled
}
