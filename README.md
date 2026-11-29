# API de gestión de productos

Caso de estudio desarrollado para presentar una prueba técnica basada en una Web API de gestión de productos con **.NET 10**.

El proyecto demuestra la aplicación práctica de:

- Domain-Driven Design (DDD)
- Clean Architecture
- CQRS
- MediatR
- Entity Framework Core
- AutoMapper
- SQL Server LocalDB
- OpenAPI

## Arquitectura

La solución está dividida en capas con dependencias orientadas hacia el dominio:

```text
ProductManagement/
├── ProductManagement.API             -> ASP.NET Core Web API y controladores
├── ProductManagement.Application     -> Casos de uso, CQRS, DTOs y Mappings
├── ProductManagement.Domain          -> Entidades, objetos de valor y reglas de dominio
└── ProductManagement.Infraestructure -> EF Core, repositorios y persistencia
```

### Flujo de una petición

```text
HTTP -> Controller -> MediatR -> Command/Query Handler -> Repositorio -> EF Core -> SQL Server
```

- Los controladores reciben las solicitudes HTTP y las envían a MediatR.
- Los commands modifican el estado mediante handlers de escritura.
- Las queries recuperan información mediante handlers de lectura.
- El dominio contiene las entidades, objetos de valor y validaciones de negocio.
- Entity Framework Core implementa el acceso a datos a través del repositorio.

## Modelo de producto

Un producto contiene:

- Identificador único
- Nombre
- Fecha de producción
- Fecha de caducidad
- Tipo de producto
- Valor

La entidad `Product` valida que el nombre y el valor no sean nulos, que el tipo sea válido y que la fecha de producción no sea posterior a la de caducidad.

## Requisitos

- Windows
- .NET SDK 10
- SQL Server LocalDB
- Visual Studio 2026 o una terminal compatible con .NET CLI

## Configuración y ejecución

1. Clona el repositorio:

   ```powershell
   git clone https://github.com/jagarciar/cp-api-facturacion-ddd-cleanarchitecture-cqrs-mediatr.git
   cd cp-api-facturacion-ddd-cleanarchitecture-cqrs-mediatr
   ```

2. Revisa la cadena de conexión en `ProductManagement/ProductManagement.API/appsettings.json`. Por defecto utiliza SQL Server LocalDB:

   ```json
   "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;..."
   ```

3. Ejecuta las migraciones desde la carpeta de la solución:

   ```powershell
   dotnet ef database update --project .\ProductManagement\ProductManagement.Infraestructure --startup-project .\ProductManagement\ProductManagement.API
   ```

4. Inicia la API:

   ```powershell
   dotnet run --project .\ProductManagement\ProductManagement.API
   ```

La API se ejecuta por defecto en `http://localhost:5194` y `https://localhost:7161`.

En el entorno de desarrollo, la especificación OpenAPI queda disponible en:

- `http://localhost:5194/openapi/v1.json`

## Endpoints

Base URL: `/api/Product`

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/Product/{id}` | Obtiene un producto por identificador |
| `GET` | `/api/Product` | Obtiene todos los productos |
| `POST` | `/api/Product` | Crea un producto |
| `PUT` | `/api/Product/{id}` | Actualiza un producto |
| `DELETE` | `/api/Product/{id}` | Elimina un producto |

### Ejemplo de creación

```http
POST /api/Product
Content-Type: application/json

{
  "name": "Leche entera",
  "productionDate": "2026-11-29",
  "expirationDate": "2026-12-15",
  "type": 0,
  "value": 1.25
}
```

## Tecnologías principales

- ASP.NET Core Web API
- .NET 10
- MediatR 15
- AutoMapper 17
- Entity Framework Core 10
- SQL Server LocalDB
- OpenAPI

