# Logistics Platform

MVP base para una plataforma logística en .NET 9 con Clean Architecture, PostgreSQL, Entity Framework Core, Swagger y health checks.

## Requisitos

- .NET SDK 9 o superior con soporte para `net9.0`
- Docker y Docker Compose
- EF Core CLI (`dotnet ef`)

## Ejecutar PostgreSQL

```bash
docker compose up -d
```

La base de datos queda expuesta en:

```text
Host=localhost
Port=5433
Database=logistics
Username=postgres
Password=postgres
```

## Restaurar Y Compilar

```bash
dotnet restore LogisticsPlatform.slnx
dotnet build LogisticsPlatform.slnx
```

## Aplicar Migraciones

```bash
dotnet ef database update \
  --project src/Logistics.Infrastructure \
  --startup-project src/Logistics.Api \
  --context AppDbContext
```

## Ejecutar La API

```bash
dotnet run --project src/Logistics.Api
```

Endpoints disponibles:

- Swagger UI: `https://localhost:<port>/swagger`
- Health check: `https://localhost:<port>/health`
- Registro: `POST https://localhost:<port>/api/auth/register`
- Login: `POST https://localhost:<port>/api/auth/login`
- Refresh token: `POST https://localhost:<port>/api/auth/refresh`
- Crear shipment: `POST https://localhost:<port>/api/shipments` (`Customer`)
- Ver mis shipments: `GET https://localhost:<port>/api/shipments/my` (`Customer`)
- Asignar conductor: `POST https://localhost:<port>/api/shipments/{shipmentId}/assign-driver` (`Operator`)
- Asignar vehiculo: `POST https://localhost:<port>/api/shipments/{shipmentId}/assign-vehicle` (`Operator`)
- Actualizar estado: `PATCH https://localhost:<port>/api/shipments/{shipmentId}/status` (`Operator`)
- Subir evidencia de entrega: `POST https://localhost:<port>/api/shipments/{shipmentId}/delivery-evidence` (`Driver`)
- Reportar incidente: `POST https://localhost:<port>/api/shipments/{shipmentId}/incidents` (`Driver`)
- Crear ruta: `POST https://localhost:<port>/api/routes` (`Operator`)
- Recalcular ruta: `POST https://localhost:<port>/api/routes/{routeId}/recalculate` (`Operator`)

La autenticacion y el modelo de permisos estan documentados en [AUTHENTICATION.md](AUTHENTICATION.md).

## Modulo Shipments

El modulo usa CQRS simple con MediatR:

- Commands en `Logistics.Application/Features/Shipments/Commands`
- Queries en `Logistics.Application/Features/Shipments/Queries`
- DTOs en `Logistics.Application/Features/Shipments/Dtos`
- Interfaces de repositorio en `Logistics.Application/Common/Contracts`
- Implementaciones EF Core en `Logistics.Infrastructure/Repositories`

Reglas de asignacion relevantes:

- El conductor se asigna con una ruta obligatoria.
- El dominio valida disponibilidad del conductor contra shipments activos.
- El dominio valida capacidad del vehiculo antes de asignarlo.
- El shipment pasa a `Assigned` solo cuando tiene conductor, ruta y vehiculo.

### Evidencia De Entrega

El driver asignado puede subir evidencia de entrega con:

- Imagen o URL de imagen.
- Timestamp de captura.
- Coordenadas GPS.
- Usuario responsable tomado del JWT.

Application usa `IAValidationService` como puerto para validacion automatizada. La implementacion actual en Infrastructure es simulada y extrae:

- Nombre del receptor.
- Numero de identificacion.
- Tracking number.

Resultados posibles:

- `Approved`: la evidencia se guarda y el shipment pasa a `Delivered`.
- `PendingReview`: la evidencia se guarda y el shipment pasa a `PendingReview`.
- `Rejected`: la evidencia se guarda y el shipment permanece `InTransit`.

La simulacion marca `Rejected` si la URL contiene `reject`, `PendingReview` si contiene `review` o `mismatch`, y `Approved` en el resto de casos.

### Incidentes

Tipos soportados:

- `WrongAddress`
- `RecipientAbsent`
- `VehicleFailure`
- `DamagedCargo`
- `Accident`

Los drivers asignados pueden reportar incidentes. Al reportar un incidente, el dominio lo agrega al shipment, cambia el shipment a `PendingReview` y emite el evento interno `IncidentReported`.

## Eventos Internos Y Notificaciones

El dominio emite eventos internos sin depender de MediatR ni infraestructura:

- `ShipmentCreated`
- `ShipmentAssigned`
- `DeliveryCompleted`
- `IncidentReported`

`AppDbContext` publica los eventos despues de `SaveChanges` mediante `IDomainEventDispatcher`. Application adapta esos eventos a handlers MediatR y usa `INotificationService`.

La implementacion actual de `NotificationService` es simulada:

- Email notification: escribe un log estructurado.
- In-app notification: escribe un log estructurado.

Esto deja el contrato listo para reemplazarlo por email real, push notifications, SignalR o una cola de mensajes.

## Modulo Routes

El modulo de rutas tambien usa CQRS simple:

- `CreateRouteCommand` crea rutas con origen, destino, distancia estimada y hora estimada de entrega.
- `RecalculateRouteCommand` recalcula una ruta a partir de un incidente.
- `IRouteCalculationService` vive en Application como puerto para calculo de rutas.
- `RouteCalculationService` vive en Infrastructure y simula el calculo; puede reemplazarse por un proveedor externo sin cambiar handlers.

## Crear Nuevas Migraciones

```bash
dotnet ef migrations add NombreDeLaMigracion \
  --project src/Logistics.Infrastructure \
  --startup-project src/Logistics.Api \
  --context AppDbContext \
  --output-dir Persistence/Migrations
```

Las entidades y configuraciones de EF Core deben agregarse en `Logistics.Infrastructure/Persistence/Configurations` cuando existan modelos de dominio persistibles.
