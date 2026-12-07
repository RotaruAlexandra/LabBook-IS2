# LabBook – rezervarea echipamentelor din laboratoare (IS2 2026–2027)

ASP.NET Core MVC (.NET 8), EF Core, PostgreSQL, Razor + Bootstrap 5, Docker Compose. Interfața este în română.

## Pornire
```bash
./scripts/up.sh      # creează .env din .env.example, construiește și pornește
```
Aplicația rulează pe http://localhost:8080. Schema și datele demo se creează la prima pornire.

| Script | Rol |
|---|---|
| `scripts/up.sh` | build + pornire (web + db) |
| `scripts/down.sh` | oprire (datele rămân în volum) |
| `scripts/reset.sh` | oprire + ștergerea volumului (bază goală, la următorul `up` se reîncarcă demo) |
| `scripts/logs.sh [serviciu]` | loguri live |

Teste: `dotnet test LabBook.Tests`. Documentația Etapei 1: [docs/Etapa1-Proiectare.md](docs/Etapa1-Proiectare.md).

## Cerință din specificații → unde se vede în cod
| Cerință | Unde |
|---|---|
| Controlere subțiri, fără logică/DB | `Controllers/CrudController.cs`, `Controllers/Controllers.cs`: doar HTTP → serviciu → View |
| Servicii cu toată logica | `Services/EntityServices.cs`, `Services/ReservationService.cs`, `Services/CrudService.cs` |
| DbContext pentru DB | `Data/LabBookDbContext.cs`; accesat doar din `Repositories/EfRepository.cs` |
| DTO distinct de entități | `DTOs/Dtos.cs`; view-urile folosesc doar `@model …Dto` |
| Interfețe pentru servicii și repository | `Services/Interfaces/IServices.cs`, `Repositories/Interfaces/IRepositories.cs` |
| DI nativ, fără `new` pe dependențe | `Infrastructure/Infrastructure.cs` |
| Reguli ca `IReservationRule` (OCP) | `Services/Rules/Rules.cs`; înregistrate automat din assembly, `ReservationService` doar le iterează |
| Reguli configurabile | secțiunea `Reservation` din `appsettings.json` → `Infrastructure/Infrastructure.cs` |
| ISP: citire separată de scriere | `IReadRepository`/`IWriteRepository`, `IQueryService`/`ICommandService`, `IReservationCancellation`, `IUpcomingReservationsQuery` (Home depinde doar de ultima) |
| LSP | `EfRepository<T>` implementează ambele interfețe; orice implementare e substituibilă; regulile sunt interschimbabile |
| Restricții la ștergere | `DeleteBlockerAsync` în servicii + `DeleteBehavior.Restrict` în DbContext |
| Unicitate | validare în servicii + indecși unici în DbContext |
| Docker multi-stage, non-root | `Dockerfile` (`USER app`) |
| Compose: volum, healthcheck, `service_healthy`, `.env` | `docker-compose.yml`, `.env.example` |
| Scripturi up/down/reset/logs | `scripts/` |
| Schema + date demo la pornire | `Data/DatabaseInitializer.cs` |
| Etapa 1 (stories, backlog, arhitectură, ERD) | `docs/Etapa1-Proiectare.md`, `docs/backlog.csv` |

## Stare verificare și limitări
- **Nu am putut compila**: în mediul de lucru nu era disponibil SDK-ul .NET și nici Docker. Codul nu a fost nici rulat, nici testat. Rulați `dotnet build`, `dotnet test LabBook.Tests` și `./scripts/up.sh` și corectați eventualele erori.
- Fără autentificare: oricine poate alege orice utilizator la rezervare, deci rolurile nu au efect.
- `EnsureCreated` în loc de migrări: modificările ulterioare de schemă cer `./scripts/reset.sh` sau trecerea la migrări.
- Suprapunerile se verifică în serviciu, fără constrângere în DB: două cereri simultane pot trece amândouă (soluție: exclusion constraint în PostgreSQL).
- Orele sunt locale, fără fus orar (`TZ=Europe/Bucharest` în compose). Nu există pagină de eroare personalizată.
- Validare doar pe server (fără jQuery validation). Lista de rezervări nu are paginare; „următoarele rezervări” se ordonează în memorie.
- Containerul web nu are healthcheck (imaginea aspnet nu include curl). Scripturile sunt doar `.sh` (pe Windows: Git Bash/WSL).
