# Reorganización a Clean/Hexagonal Architecture

Hecho:

- Se han creado las carpetas principales para arquitectura hexagonal (Domain, Application, Infrastructure, Presentation) y subcarpetas según el diagrama provisto.
- Los archivos existentes fueron movidos a `Presentation` y `Presentation/AppSettings`.

Carpetas creadas (vacías con .gitkeep):

- Domain/Entities
- Domain/Ports
- Domain/IServices
- Domain/IRepositories
- Application/UseCases
- Application/DTOs
- Application/AutoMapping
- Infrastructure/Data/DbContext
- Infrastructure/Adapters/Repositories
- Infrastructure/Services/AWS
- Infrastructure/Services/Email
- Infrastructure/ThirdParty
- Presentation/Controllers
- Presentation/DTOs/Request
- Presentation/Middleware
- Presentation/AppSettings

Archivos movidos:

- `Program.cs` -> `Presentation/Program.cs`
- `appsettings.json` -> `Presentation/AppSettings/appsettings.json`
- `appsettings.Development.json` -> `Presentation/AppSettings/appsettings.Development.json`
- `StudyMate-AI.http` -> `Presentation/StudyMate-AI.http`

Nota: El fichero del proyecto (`StudyMate-AI.csproj`) se mantiene en la raíz del proyecto. No se ha añadido lógica nueva; solo reubicación y creación de carpetas vacías.
