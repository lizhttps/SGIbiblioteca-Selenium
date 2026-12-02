# 📚 SGIbiblioteca - Pruebas Automatizadas con Selenium (Tarea 4)

Repositorio para la **Tarea 4: Pruebas Automatizadas con Selenium** (ITLA), implementado sobre el **Sistema de Gestión Integral de Biblioteca (SGIbiblioteca)**.

---

## 🛠️ Tecnologías del Proyecto Base

- **Backend / Web:** ASP.NET Core 8 MVC (`SGI.WEB`) + Web API REST (`SGI.APII`)
- **ORM y Base de Datos:** Entity Framework Core 8 + SQL Server (`SIGEBI`)
- **Frontend:** Razor Views + Bootstrap + jQuery
- **Autenticación:** Cookie Authentication con roles (`Bibliotecario`, `Estudiante`, `Docente`)

---

## 🧪 Pruebas Automatizadas (Selenium WebDriver)

- **Herramienta:** Selenium WebDriver *(sin uso de Selenium IDE)*
- **Flujos cubiertos:**
  - Inicio de sesión (`Account/Login`)
  - Operaciones CRUD sobre el módulo de **Libros** (`Crear`, `Leer/Listar`, `Actualizar`, `Eliminar`)
- **Tipos de prueba por flujo:**
  - ✅ Camino feliz
  - ❌ Prueba negativa
  - ⚠️ Prueba de límites
    
- **Evidencias generadas automáticamente:**
  - Reporte HTML con resultados de ejecución ([`reports/TestReport.html`](reports/TestReport.html))
  - Capturas de pantalla automáticas por cada escenario de prueba ([`screenshots/`](screenshots/))


## 🚀 Cómo Ejecutar la Aplicación y las Pruebas

### 1. Clonar el repositorio
```bash
git clone https://github.com/lizhttps/SGIbiblioteca-Selenium.git
cd SGIbiblioteca-Selenium
```

### 2. Configurar la base de datos
Verificar la cadena de conexión `SigebiDB` en `SGI.APII/appsettings.json` apuntando a tu instancia de SQL Server.

### 3. Iniciar la API y la Web (en ese orden)
```powershell
# Terminal 1 — Iniciar SGI.APII (https://localhost:7289)
dotnet run --project SGI.APII --launch-profile https

# Terminal 2 — Iniciar SGI.WEB (https://localhost:7044)
dotnet run --project SGI.WEB --launch-profile https
```

### 4. Ejecutar las pruebas automatizadas con Selenium
Crear `SGI.SeleniumTests/appsettings.Local.json` con las credenciales de un usuario `Bibliotecario`:
```json
{
  "SeleniumSettings": {
    "BibliotecarioEmail": "correo@ejemplo.com",
    "BibliotecarioPassword": "tu_password"
  }
}
```
Luego ejecutar:
```powershell
dotnet test SGI.SeleniumTests/SGI.SeleniumTests.csproj
```
El reporte HTML se genera automáticamente en `reports/TestReport.html` junto con las capturas en `screenshots/`.

---

## 📦 Arquitectura de `SGIbiblioteca`

| Capa | Proyecto | Descripción |
|---|---|---|
| Dominio | `SGIbiblioteca.Domain` | Entidades y contratos |
| Aplicación | `SGI.Application` | Servicios de negocio y DTOs |
| Persistencia | `SGI.Persistence` | Repositorios y `SigebiContext` (EF Core) |
| Infraestructura | `SGI.Infraestructure` / `SGI.IO` | Inyección de dependencias |
| API | `SGI.APII` | Web API REST (`https://localhost:7289/api/`) |
| Presentación | `SGI.WEB` | ASP.NET Core MVC (`https://localhost:7044`) |

---


