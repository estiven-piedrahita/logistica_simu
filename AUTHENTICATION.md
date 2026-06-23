# Autenticacion Y Autorizacion

La API usa ASP.NET Identity para usuarios/roles y JWT Bearer para autenticar peticiones HTTP.

## Roles

Roles soportados:

- `Customer`
- `Driver`
- `Operator`
- `Admin`

El registro publico solo permite `Customer` y `Driver`. `Operator` y `Admin` son roles privilegiados y deben crearse mediante un proceso controlado de backoffice, seed administrativo o herramienta operacional futura.

## Endpoints

### Registro

```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "customer@example.com",
  "password": "Password1",
  "firstName": "Jane",
  "lastName": "Doe",
  "role": "Customer"
}
```

Respuesta:

```json
{
  "accessToken": "...",
  "refreshToken": "...",
  "accessTokenExpiresAt": "2026-06-23T00:00:00+00:00",
  "refreshTokenExpiresAt": "2026-06-30T00:00:00+00:00",
  "user": {
    "id": "00000000-0000-0000-0000-000000000000",
    "email": "customer@example.com",
    "firstName": "Jane",
    "lastName": "Doe",
    "roles": ["Customer"]
  }
}
```

### Login

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "customer@example.com",
  "password": "Password1"
}
```

### Refresh Token

```http
POST /api/auth/refresh
Content-Type: application/json

{
  "refreshToken": "..."
}
```

## Flujo JWT

1. El cliente registra un usuario o inicia sesion.
2. La API valida credenciales con ASP.NET Identity.
3. Infrastructure emite un access token JWT firmado con `HMAC SHA-256`.
4. La respuesta incluye un refresh token opaco.
5. El cliente envia el access token en cada request protegida:

```http
Authorization: Bearer <access-token>
```

6. Cuando el access token expira, el cliente llama `POST /api/auth/refresh`.
7. El refresh token se valida contra PostgreSQL mediante hash.
8. Si es valido, se rota: el token anterior queda revocado y se emite un nuevo access token y refresh token.

## Decisiones De Seguridad

- Los refresh tokens se guardan hasheados con SHA-256; el valor plano solo se devuelve al cliente una vez.
- Los refresh tokens son rotados en cada uso para reducir impacto ante filtraciones.
- El access token es corto por defecto: `15` minutos.
- El refresh token dura `7` dias por defecto.
- El secreto JWT debe tener minimo 32 caracteres.
- `Admin` y `Operator` no pueden ser creados desde registro publico.
- Password policy inicial: minimo 8 caracteres, requiere mayuscula, minuscula y digito.
- Swagger soporta Bearer token mediante el boton `Authorize`.
- En produccion, `Jwt:Secret` debe venir de variables de entorno, user-secrets o un secret manager, no de `appsettings.json`.

## Modelo De Permisos

Las politicas se registran con el mismo nombre del rol:

- Policy `Customer` requiere rol `Customer`.
- Policy `Driver` requiere rol `Driver`.
- Policy `Operator` requiere rol `Operator`.
- Policy `Admin` requiere rol `Admin`.

Uso esperado en endpoints:

```csharp
.RequireAuthorization(ApplicationRoles.Admin)
```

Para endpoints que acepten varios roles, usar `RequireRole` o una policy especifica cuando se defina el caso de uso.

## Configuracion

```json
{
  "Jwt": {
    "Issuer": "LogisticsPlatform",
    "Audience": "LogisticsPlatform.Api",
    "Secret": "development-only-secret-key-change-before-production",
    "AccessTokenMinutes": 15,
    "RefreshTokenDays": 7
  }
}
```

En variables de entorno:

```bash
export Jwt__Secret="replace-with-a-strong-secret-of-at-least-32-characters"
```
