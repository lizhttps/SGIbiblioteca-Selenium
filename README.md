# 📚 SGIbiblioteca — Sistema de Gestión Integral de Biblioteca

Sistema web para la gestión completa de una biblioteca, incluyendo administración de libros, usuarios, préstamos, devoluciones, penalizaciones, notificaciones y reportes.

## 🛠️ Tecnologías

- **Backend:** ASP.NET Core 8 MVC + Web API
- **ORM:** Entity Framework Core 8
- **Base de datos:** SQL Server
- **Frontend:** Razor Views + Bootstrap + jQuery
- **Autenticación:** Cookie Authentication con roles

## 📦 Arquitectura del Proyecto

| Capa | Proyecto | Descripción |
|---|---|---|
| Dominio | `SGIbiblioteca.Domain` | Entidades y contratos (interfaces) |
| Aplicación | `SGI.Application` | Servicios de negocio, DTOs e interfaces |
| Persistencia | `SGI.Persistence` | Repositorios y DbContext (EF Core) |
| Infraestructura | `SGI.Infraestructure` | Registro de dependencias |
| API | `SGI.APII` | Web API REST con controladores por entidad |
| Presentación | `SGI.WEB` | MVC con vistas Razor, servicios HTTP y ViewComponents |
| Tests | `SGI.Applicatioon.Test` / `SGI.Persistencee.Test` | Pruebas unitarias |

## 🔐 Autenticación y Roles

- Login y registro de usuarios con Cookie Authentication
- Rol **Bibliotecario**: acceso completo a todos los módulos
- Usuarios autenticados: acceso limitado según permisos

## 📋 Módulos

### 📖 Libros
CRUD completo para gestionar el catálogo de la biblioteca (título, autor, ISBN, etc.)

### 👤 Usuarios
Administración de miembros/usuarios del sistema (restringido a Bibliotecario)

### 📤 Préstamos
Solicitud y gestión de préstamos de libros, con vista de solicitud dedicada

### 📥 Devoluciones
Registro y control de devolución de libros prestados

### ⚠️ Penalizaciones
Gestión de multas por retrasos o incumplimientos

### 🔔 Notificaciones
Envío y consulta de notificaciones para los usuarios

### 📊 Reportes
- Libros más prestados
- Préstamos por usuario

## 🚀 Cómo Ejecutar

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/lizhttps/SGIbiblioteca.git
   ```

2. Configurar la cadena de conexión en `appsettings.json` de `SGI.APII` y `SGI.WEB`

3. Aplicar migraciones:
   ```bash
   dotnet ef database update --project SGI.Persistence --startup-project SGI.APII
   ```

4. Ejecutar ambos proyectos (`SGI.APII` en puerto 7289 y `SGI.WEB`):
   ```bash
   dotnet run --project SGI.APII
   dotnet run --project SGI.WEB
   ```

## 👤 Autor

Desarrollado como proyecto académico — ITLA
