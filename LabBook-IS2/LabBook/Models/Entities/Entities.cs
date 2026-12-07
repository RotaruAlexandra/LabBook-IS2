using LabBook.Models.Enums;

namespace LabBook.Models.Entities;

public interface IEntity { int Id { get; set; } }

public class AppUser : IEntity
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Student;
    public List<Reservation> Reservations { get; set; } = [];
}

public class Equipment : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string InventoryNumber { get; set; } = "";
    public string? Description { get; set; }
    public EquipmentStatus Status { get; set; } = EquipmentStatus.Available;
    public int LaboratoryId { get; set; }
    public Laboratory Laboratory { get; set; } = null!;
    public int CategoryId { get; set; }
    public EquipmentCategory Category { get; set; } = null!;
    public List<Reservation> Reservations { get; set; } = [];
}

public class EquipmentCategory : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Equipment> Equipment { get; set; } = [];
}

public class Laboratory : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public string? Description { get; set; }
    public List<Equipment> Equipment { get; set; } = [];
}

public class Reservation : IEntity
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Purpose { get; set; } = "";
    public string? ThesisTitle { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Active;
}
