# Arquitectura

Este MVP usa Clean Architecture con cuatro proyectos bajo `src`:

- `Logistics.Api`
- `Logistics.Application`
- `Logistics.Domain`
- `Logistics.Infrastructure`

Todos los proyectos apuntan a `.NET 9` mediante `net9.0`.

## Capas

### Logistics.Domain

Contiene el modelo de negocio puro: agregados, value objects, eventos de dominio, reglas e invariantes. No referencia ningún otro proyecto ni depende de frameworks externos.

Responsabilidades esperadas:

- Modelar conceptos centrales de logística.
- Proteger invariantes del dominio.
- Publicar eventos de dominio cuando una regla relevante ocurra.
- Mantenerse independiente de persistencia, HTTP, mensajería y autenticación.

### Logistics.Application

Orquesta casos de uso con vertical slices. Referencia únicamente a `Logistics.Domain`.

Responsabilidades esperadas:

- Definir commands, queries, handlers y validators por feature.
- Definir contratos/puertos que Infrastructure implementará.
- Coordinar reglas de aplicación sin conocer detalles de infraestructura.
- Exponer servicios de aplicación mediante `AddApplication`.

La carpeta `Features` será la raíz para cada slice vertical. Cada feature debe agrupar sus operaciones, validadores y modelos de request/response relacionados, evitando una organización horizontal por tipo técnico.

Ejemplo de convención futura:

```text
Logistics.Application/
  Features/
    Auth/
    Drivers/
    Reports/
    Routes/
    Shipments/
      CreateShipment/
      AssignCarrier/
      TrackShipment/
    Vehicles/
```

### Logistics.Infrastructure

Implementa detalles externos y referencia a `Logistics.Application` y `Logistics.Domain`.

Responsabilidades esperadas:

- Persistencia con Entity Framework Core y PostgreSQL.
- Implementaciones de contratos definidos en Application.
- Integraciones externas.
- Autenticación/autorización técnica cuando aplique.
- Registro de servicios mediante `AddInfrastructure`.

### Logistics.Api

Es el composition root y la entrada HTTP. Referencia a `Logistics.Application` y `Logistics.Infrastructure`.

Responsabilidades esperadas:

- Configurar DI, middleware y endpoints.
- Recibir requests HTTP y delegarlas a Application.
- Definir concerns propios de API: versionado, OpenAPI, filtros, middleware y presentación de errores.
- No contener reglas de negocio.

## Referencias Entre Proyectos

La dirección de dependencias queda así:

```text
Logistics.Api
  -> Logistics.Application
  -> Logistics.Infrastructure

Logistics.Infrastructure
  -> Logistics.Application
  -> Logistics.Domain

Logistics.Application
  -> Logistics.Domain

Logistics.Domain
  -> ninguna capa interna
```

Esto mantiene el dominio en el centro y evita que Application dependa de detalles técnicos.

## Flujo De Una Petición

1. `Logistics.Api` recibe la petición HTTP en un endpoint.
2. El endpoint transforma la entrada HTTP en un command/query de Application.
3. Application ejecuta el caso de uso dentro del slice correspondiente.
4. Si necesita persistencia o servicios externos, Application usa contratos propios.
5. Infrastructure implementa esos contratos y resuelve detalles como base de datos o proveedores externos.
6. Application devuelve un resultado al endpoint.
7. Api transforma el resultado en una respuesta HTTP.

## Decisiones Tomadas

- Se eliminó el endpoint `WeatherForecast` y los `Class1.cs` de plantilla para dejar una base limpia.
- Se configuró `.NET 9` en todos los proyectos con `TargetFramework` `net9.0`.
- Se centralizó el registro de dependencias en `AddApplication` y `AddInfrastructure`.
- Se dejaron preparadas carpetas de `Features` por capacidad logística inicial: `Auth`, `Drivers`, `Reports`, `Routes`, `Shipments` y `Vehicles`, sin agregar casos de uso todavía.
- Se conservaron referencias de proyecto compatibles con Clean Architecture.
- Se agregaron carpetas base para endpoints, middleware, contratos, behaviors, excepciones, dominio e infraestructura sin implementar lógica prematura.
