# LabBook – Etapa 1: Proiectare

Curs: Inginerie Software II – Proiect IS2 – Serviciu WEB (deadline 10.01.2027).

## 1. Echipa și împărțirea muncii
> Completați numele echipei (1–4 studenți). Tabelul e un exemplu de împărțire.

| Student | Responsabilități |
|---|---|
| Student 1 | Entități, DbContext, repository-uri, date demo |
| Student 2 | Servicii și reguli de rezervare, teste |
| Student 3 | Controlere, view-uri Razor, DTO-uri |
| Student 4 | Docker, scripturi, documentație |

## 2. User stories și criterii de acceptare

| ID | Poveste | Criterii de acceptare |
|---|---|---|
| US-01 | Ca **student** vreau să rezerv un echipament pe un interval, ca să nu se suprapună cu alții. | • Rezervarea se salvează dacă toate regulile sunt respectate.<br>• Dacă există o rezervare activă suprapusă pe același echipament, se afișează „Echipamentul este deja rezervat în intervalul ales.”<br>• Rezervările anulate nu blochează intervalul. |
| US-02 | Ca **administrator** vreau reguli de rezervare configurabile, ca să le pot ajusta fără a schimba codul. | • Durata maximă 4 h, aceeași zi, doar zile lucrătoare, 08:00–20:00.<br>• Nu în trecut și nu cu mai mult de 60 de zile înainte.<br>• Doar echipamentele cu starea Available pot fi rezervate.<br>• Valorile se schimbă din `appsettings.json`. |
| US-03 | Ca **student** vreau să anulez o rezervare activă, ca să eliberez echipamentul. | • Butonul „Anulează” apare doar la rezervările active.<br>• După anulare, statusul devine „Anulată”.<br>• Anularea unei rezervări deja anulate dă mesaj de eroare. |
| US-04 | Ca **utilizator** vreau să văd pe pagina principală următoarele rezervări active. | • Se afișează cele mai apropiate 10 rezervări active, în ordine cronologică.<br>• Fără rezervări: mesajul „Nu există rezervări active.” |
| US-05 | Ca **administrator de laborator** vreau să gestionez echipamentele. | • CRUD complet prin interfață.<br>• Numărul de inventar este unic.<br>• Un echipament cu rezervări nu poate fi șters (mesaj clar). |
| US-06 | Ca **administrator** vreau să gestionez laboratoarele și categoriile. | • CRUD complet; numele categoriei este unic.<br>• Un laborator sau o categorie cu echipamente nu poate fi șters(ă), cu mesaj clar. |
| US-07 | Ca **administrator** vreau să gestionez utilizatorii (Student / Coordonator / Admin). | • CRUD complet; emailul este unic.<br>• Un utilizator cu rezervări nu poate fi șters. |

## 3. Backlog și structura pe Git
Backlog: [`backlog.csv`](backlog.csv) (coloane: title, body, labels, milestone). Import în GitHub (issue-uri, apoi adăugate în GitHub Projects):
```bash
tail -n +2 docs/backlog.csv | python3 -c "import csv,sys,subprocess
for t,b,l,m in csv.reader(sys.stdin): subprocess.run(['gh','issue','create','-t',t,'-b',b,'-l',l])"
```
Structura repository-ului:
```
LabBook-IS2/
├── LabBook/            # aplicația ASP.NET Core MVC
├── LabBook.Tests/      # teste xUnit
├── docs/               # documentație + backlog.csv
├── scripts/            # up / down / reset / logs
├── Dockerfile, docker-compose.yml, .env.example
└── README.md
```
Branch-uri: `main` (stabil) și `feature/<id>-<nume>` per user story, integrate prin pull request cu review de la un coleg.

## 4. Arhitectura
```mermaid
flowchart TD
    B[Browser] --> V[Views Razor + DTO]
    V --> C[Controllers - subțiri]
    C -->|interfețe IQueryService / ICommandService| S[Services - logica de business]
    S --> R[IReservationRule - reguli separate]
    S -->|IReadRepository / IWriteRepository| P[EfRepository]
    P --> D[LabBookDbContext]
    D --> DB[(PostgreSQL)]
```
- **Controlere:** HTTP → serviciu → View; fără logică și fără acces la DB.
- **Servicii:** toată logica de business; mapează entitățile în DTO-uri (view-urile nu văd entitățile).
- **Reguli:** fiecare regulă e o clasă `IReservationRule`; o regulă nouă nu modifică `ReservationService` (Open/Closed).
- **Dependențe:** doar prin interfețe, injectate cu DI nativ .NET (Dependency Inversion).
- **Interfețe separate:** citire (`IQueryService`, `IReadRepository`) vs. scriere (`ICommandService`, `IWriteRepository`).

## 5. Baza de date
```mermaid
erDiagram
    LABORATORY ||--o{ EQUIPMENT : contine
    EQUIPMENT_CATEGORY ||--o{ EQUIPMENT : clasifica
    EQUIPMENT ||--o{ RESERVATION : rezervat
    APP_USER ||--o{ RESERVATION : face
    LABORATORY { int Id PK
        string Name
        string Location
        string Description }
    EQUIPMENT_CATEGORY { int Id PK
        string Name UK }
    EQUIPMENT { int Id PK
        string Name
        string InventoryNumber UK
        string Description
        string Status "Available, InMaintenance, Retired"
        int LaboratoryId FK
        int CategoryId FK }
    APP_USER { int Id PK
        string FullName
        string Email UK
        string Role "Student, Coordinator, Admin" }
    RESERVATION { int Id PK
        int EquipmentId FK
        int UserId FK
        datetime StartTime
        datetime EndTime
        string Purpose
        string ThesisTitle
        string Status "Active, Cancelled" }
```
Ștergerile sunt restricționate (`DeleteBehavior.Restrict`): laborator/categorie cu echipamente, echipament/utilizator cu rezervări nu pot fi șterse. Enum-urile se salvează ca text.
