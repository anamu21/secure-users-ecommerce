# SecureUsers - Autenticación, Roles y CRUD Admin

Este proyecto de ejemplo cumple las historias que me compartiste:

## Historias cubiertas

### 1) Registro Comprador
**Como Usuario Comprador quiero registrarme...**

- Endpoint: `POST /api/usuarios`
- Valida campos obligatorios: `email`, `password`
- Valida email único
- Hash de contraseña usando **ASP.NET Core Identity**
- Asigna automáticamente el rol **Comprador**

### 2) Middleware de autorización JWT
**Verifica el JWT en cada petición...**

- Si el token es inválido o expirado → **401**
- Si falta el rol requerido → **403**
- Configurado con `AddAuthentication().AddJwtBearer()`

### 3) CRUD Admin de usuarios
**Como Administrador quiero listar, actualizar y eliminar...**

- `GET /api/usuarios` solo Admin
- `PUT /api/usuarios/{id}`:
  - Permite cambiar `Name`, `Role`, `Status`
  - **No permite cambiar su propio rol**
- `DELETE /api/usuarios/{id}`:
  - **No permite eliminar a un Administrador**

---

## Tecnologías

- .NET 8
- ASP.NET Core Identity
- JWT
- EF Core
- PostgreSQL (Npgsql)

> Si necesitas MySQL, cambia el provider en `SecureUsers.Infrastructure.csproj` y en `Program.cs`.

---

## Cómo correr

1) Configura tu conexión en:

`src/SecureUsers.Api/appsettings.json`

2) Ejecuta:

```bash
dotnet restore
dotnet build
dotnet run --project src/SecureUsers.Api
```

3) En desarrollo tendrás Swagger:
- `/swagger`

---

## Usuario Admin de demo

Se crea automáticamente al iniciar la app:

- Email: `admin@demo.com`
- Password: `Admin123*`

---

## Pruebas rápidas con Postman

### Registro comprador
POST `http://localhost:5000/api/usuarios`

```json
{
  "email": "comprador1@demo.com",
  "password": "Comprador123*",
  "name": "Juan Comprador"
}
```

### Login
POST `http://localhost:5000/api/login`

```json
{
  "email": "admin@demo.com",
  "password": "Admin123*"
}
```

Respuesta:
```json
{
  "accessToken": "...",
  "refreshToken": "...",
  "accessTokenExpiresAt": "..."
}
```

### Listar usuarios (Admin)
GET `http://localhost:5000/api/usuarios`
Header:
`Authorization: Bearer <accessToken>`

---

## Notas de implementación

- El rol se incluye en el JWT usando `ClaimTypes.Role`.
- El estado del usuario también viaja como claim `"status"`.
- Se implementó refresh token con rotación básica (`POST /api/refresh`).
