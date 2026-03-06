# Arquitectura De Aplicacion - DummyData

## 1. Proposito
Este documento describe la arquitectura de la aplicacion `DummyData` y su agente de sincronizacion `DummyData.SchemaSync.Agent`, con enfoque en estructura de componentes, flujo de datos, integracion con base de datos y pipeline de calidad en CI.

## 2. Vista de alto nivel
La solucion tiene dos piezas principales:

1. API `DummyData` (ASP.NET Core, `net10.0`):
- Expone endpoints REST de lectura para `Users`, `Roles` y `Products`.
- Usa `Entity Framework Core` con SQL Server via `AppDbContext`.
- Publica OpenAPI y Scalar en ambiente de desarrollo.

2. CLI `DummyData.SchemaSync.Agent` (consola, `net10.0`):
- Ejecuta sincronizacion DB-first por comandos (`check`, `run`, `dto`).
- Compara modelos actuales vs scaffold EF de la base de datos.
- Genera DTOs/mappers y emite reportes de contrato para CI.

## 3. Arquitectura logica por capas
### 3.1 API Web
- Capa de presentacion: `Controllers/*Controller.cs`
- Capa de contrato: `DTOs/*.cs`
- Capa de dominio/modelo: `Models/*.cs`
- Capa de persistencia: `Data/AppDbContext.cs`

### 3.2 Agente de sincronizacion
- Entrada CLI: `src/DummyData.SchemaSync.Agent/Program.cs`
- Configuracion: `Config/SchemaSyncConfig.cs` (lee `schema-sync.json`)
- Servicios:
  - `EfScaffolder`: scaffold temporal desde SQL Server.
  - `CSharpModelParser`: lectura de entidades C#.
  - `DtoGenerator`: genera `Generated/DTOs`.
  - `MapperGenerator`: genera `Generated/Mappers`.
  - `ContractDiffService`: detecta cambios breaking/no-breaking.
  - `ReportWriter`: escribe reportes JSON/Markdown.
  - `SynchronizationService`: orquesta el flujo end-to-end.

## 4. Flujo principal de ejecucion
### 4.1 API runtime
1. `Program.cs` carga variables de `.env`.
2. Resuelve `ConnectionStrings:DefaultConnection`.
3. Registra `AppDbContext` con SQL Server y controladores.
4. Ejecuta `SeedDatabase` al iniciar (ensure created + datos iniciales).
5. Atiende requests HTTP en rutas `api/*`.

### 4.2 Sync runtime (comando `check`)
1. CLI parsea argumentos y carga configuracion.
2. Ejecuta scaffold EF en carpeta temporal.
3. Compara entidades scaffold vs `Models`.
4. Genera DTOs/mappers en memoria para evaluar diff de contrato.
5. Escribe reportes en `artifacts/`.
6. Retorna exit code:
- `0` sin cambios breaking.
- `2` con cambios breaking.
- `1` error de ejecucion.

## 5. Datos y persistencia
### 5.1 Motor y conexion
- Motor: SQL Server.
- Conexion por `appsettings.json` o variables de entorno.
- En CI, el agente usa secreto `SCHEMA_SYNC_CONNECTION`.

### 5.2 Modelo de datos actual
- `Role` (`RoleId`, `RoleName`, `IsActive`, `CreatedAt`)
- `User` (`UserId`, `Username`, `Email`, `PasswordHash`, `PasswordSalt`, `RoleId`, estado y trazabilidad)
- `Product` (`Id`, `Name`, `Category`, `Price`, `InStock`)

### 5.3 Reglas en `AppDbContext`
- Claves alternativas y unicas para `Username`, `Email`, `RoleName`.
- Indices en `Users.Email` y `Users.Username`.
- FK `Users -> Roles` con `DeleteBehavior.Restrict`.
- Defaults en estado y fechas (`SYSDATETIME()`).

## 6. Contratos API
Endpoints actuales (lectura):
- `GET /api/users`
- `GET /api/roles`
- `GET /api/products`

Cada endpoint proyecta entidades a DTOs para evitar exponer directamente el modelo de persistencia.

## 7. Seguridad y cumplimiento
- Campos sensibles definidos para sync: `PasswordHash`, `PasswordSalt` (`schema-sync.json`).
- La API no implementa autenticacion/autorizacion activa (solo `UseAuthorization` en pipeline).
- `SeedDatabase` crea usuarios iniciales con hash/salt deterministico para entorno de demo; no apto para produccion.

## 8. Integracion continua
Workflow: `.github/workflows/schema-sync-check.yml`

Pasos clave:
1. Checkout + setup .NET.
2. Restore/build del agente.
3. Ejecucion de `check` con secreto `SCHEMA_SYNC_CONNECTION`.
4. Publicacion de artefactos (`artifacts/`).

Politica de gate:
- Si el agente retorna `2`, el PR debe considerarse bloqueado por breaking changes.

## 9. Decisiones arquitectonicas
1. DB-first para reducir deriva entre base de datos y contratos de aplicacion.
2. Generacion automatica de codigo derivado (DTOs/mappers) para consistencia.
3. Reportes versionables (JSON/MD) para auditoria tecnica en PR.
4. Separacion entre app runtime y tooling de sincronizacion.

## 10. Riesgos tecnicos
1. Drift entre `Models` y `Generated/Entities` si no se ejecuta flujo de sync.
2. Ausencia de autenticacion/autorizacion efectiva para escenarios productivos.
3. Dependencia de conectividad a SQL Server en pipeline de PR.
4. Falta de pruebas automatizadas visibles para flujos de sync/API.

## 11. Recomendaciones de evolucion
1. Agregar capa de aplicacion/servicios para separar logica de controladores.
2. Introducir autenticacion (JWT/OIDC) y politicas por endpoint.
3. Incorporar pruebas de integracion para endpoints y para `SchemaSync.Agent`.
4. Definir convencion formal para no editar manualmente codigo bajo `Generated/`.

## 12. Arquitectura del proyecto
El proyecto sigue una arquitectura modular con dos ejecutables:

1. API REST (`DummyData`)
- Responsabilidad: exponer datos de dominio (`Users`, `Roles`, `Products`) via HTTP.
- Patron dominante: `Controller -> DbContext -> SQL Server`.
- Persistencia: EF Core con mapeo fluido en `AppDbContext`.

2. Agente de sincronizacion (`DummyData.SchemaSync.Agent`)
- Responsabilidad: validar y sincronizar contratos entre DB y codigo.
- Patron dominante: orquestacion de servicios especializados desde `SynchronizationService`.
- Salidas: codigo generado (`Generated/*`) y reportes (`artifacts/*`).

## 13. Stack tecnologico
- Lenguaje: `C#`
- Framework: `ASP.NET Core` (`net10.0`)
- ORM: `Entity Framework Core` + proveedor `SqlServer`
- Base de datos: `SQL Server`
- Documentacion API: `Microsoft.AspNetCore.OpenApi` + `Scalar.AspNetCore`
- Mapeo DTO: `Riok.Mapperly` (generacion de mappers)
- CLI tooling: proyecto consola `.NET` (`DummyData.SchemaSync.Agent`)
- CI/CD: `GitHub Actions` (`schema-sync-check.yml`)
- Configuracion: `appsettings.json`, `.env`, `schema-sync.json`

## 14. Diagrama de clases (principal)
```mermaid
classDiagram
direction LR

class Program {
  +Main()
  -SeedDatabase(AppDbContext)
}

class AppDbContext {
  +DbSet~User~ Users
  +DbSet~Role~ Roles
  +DbSet~Product~ Products
  +OnModelCreating(ModelBuilder)
}

class UsersController {
  -AppDbContext dbContext
  +Get() Task~ActionResult~
}

class RolesController {
  -AppDbContext dbContext
  +Get() Task~ActionResult~
}

class ProductsController {
  -AppDbContext dbContext
  +Get() Task~ActionResult~
}

class User {
  +int UserId
  +string Username
  +string Email
  +byte[] PasswordHash
  +byte[] PasswordSalt
  +int RoleId
  +bool IsActive
  +bool IsLocked
  +int FailedAttempts
  +DateTime CreatedAt
  +DateTime? LastLogin
}

class Role {
  +int RoleId
  +string RoleName
  +bool IsActive
  +DateTime CreatedAt
}

class Product {
  +int Id
  +string Name
  +string Category
  +decimal Price
  +bool InStock
}

Program --> AppDbContext
UsersController --> AppDbContext
RolesController --> AppDbContext
ProductsController --> AppDbContext
AppDbContext --> User
AppDbContext --> Role
AppDbContext --> Product
User --> Role : FK RoleId
Role "1" --> "*" User : Users
```

## 15. UML principales
### 15.1 UML de componentes
```mermaid
flowchart LR
  Dev[Developer / CI] --> CLI[SchemaSync.Agent CLI]
  CLI --> SS[SynchronizationService]
  SS --> EF[EfScaffolder]
  SS --> PAR[CSharpModelParser]
  SS --> DTO[DtoGenerator]
  SS --> MAP[MapperGenerator]
  SS --> DIFF[ContractDiffService]
  SS --> REP[ReportWriter]
  EF --> SQL[(SQL Server)]
  REP --> ART[artifacts/*.json, *.md]
  DTO --> GEN[Generated/DTOs]
  MAP --> GEN2[Generated/Mappers]

  Client[HTTP Client] --> API[DummyData API]
  API --> DBCTX[AppDbContext]
  DBCTX --> SQL
```

### 15.2 UML de secuencia (flujo `check`)
```mermaid
sequenceDiagram
  participant U as User/CI
  participant C as CLI Program
  participant S as SynchronizationService
  participant E as EfScaffolder
  participant P as CSharpModelParser
  participant D as ContractDiffService
  participant R as ReportWriter
  participant DB as SQL Server

  U->>C: dotnet run -- check --connection ...
  C->>S: RunCheckAsync(options)
  S->>E: ScaffoldAsync(root, connection, tempPath)
  E->>DB: Reverse engineering schema
  E-->>S: Scaffold result
  S->>P: ParseEntities(scaffold + Models)
  S->>D: BuildDiff(existing DTOs, generated DTOs)
  S->>R: WriteAsync(reportOut, result)
  R-->>U: schema-sync-report.json / .md
  S-->>C: SyncResult(exitCode)
  C-->>U: Exit 0/1/2
```
