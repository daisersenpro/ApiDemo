# API Demo - Sistema de Gestión de Envíos

API REST desarrollada en **.NET 8** con **C#** para la gestión de envíos de logística terrestre y marítima.

## 🚀 Tecnologías Utilizadas

- **.NET 8** - Framework principal
- **ASP.NET Core Web API** - Para crear la API REST
- **Entity Framework Core 8.0** - ORM para la base de datos
- **SQL Server** - Base de datos relacional
- **Swagger/OpenAPI** - Documentación interactiva de la API

## 📋 Prerequisitos

- .NET 8 SDK
- SQL Server (Express o superior)
- Visual Studio Code o Visual Studio 2022

## 🗄️ Base de Datos

**Servidor:** `SENPROGRAMADOR\SQLEXPRESS`  
**Base de datos:** `APIDemo`  
**Tabla:** `Envios`

### Estructura de la Tabla `Envios`

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único (clave primaria) |
| NumeroSeguimiento | string | Número de rastreo del envío |
| Cliente | string | Nombre del cliente |
| Origen | string | Ciudad/país de origen |
| Destino | string | Ciudad/país de destino |
| Peso | decimal | Peso en kilogramos |
| TipoTransporte | string | "Terrestre" o "Marítimo" |
| Estado | string | "Pendiente", "En Tránsito", "Entregado", "Cancelado" |
| FechaCreacion | datetime | Fecha de registro |
| FechaEntrega | datetime? | Fecha de entrega (nullable) |

## 🔧 Instalación

1. **Clonar el repositorio**
```bash
git clone <tu-repositorio>
cd ApiDemo
```

2. **Restaurar paquetes NuGet**
```bash
dotnet restore
```

3. **Configurar la cadena de conexión**

Edita `appsettings.json` con tus credenciales de SQL Server:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR;Database=APIDemo;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True;"
  }
}
```

4. **Aplicar las migraciones**
```bash
dotnet ef database update
```

5. **Ejecutar la aplicación**
```bash
dotnet run
```

La API estará disponible en: `http://localhost:5082`

## 📡 Endpoints de la API

### Base URL: `http://localhost:5082/api/Envios`

| Método | Endpoint | Descripción | Código de Respuesta |
|--------|----------|-------------|---------------------|
| GET | `/api/Envios` | Obtener todos los envíos | 200 OK |
| GET | `/api/Envios/{id}` | Obtener un envío por ID | 200 OK / 404 Not Found |
| POST | `/api/Envios` | Crear un nuevo envío | 201 Created |
| PUT | `/api/Envios/{id}` | Actualizar un envío | 204 No Content / 404 Not Found |
| DELETE | `/api/Envios/{id}` | Eliminar un envío | 204 No Content / 404 Not Found |

## 📝 Ejemplo de Uso

### Crear un envío (POST)
```json
POST /api/Envios
Content-Type: application/json

{
  "numeroSeguimiento": "ENV-2026-001",
  "cliente": "Juan Pérez",
  "origen": "Lima, Perú",
  "destino": "Santiago, Chile",
  "peso": 25.5,
  "tipoTransporte": "Marítimo",
  "estado": "Pendiente",
  "fechaCreacion": "2026-02-15T10:00:00",
  "fechaEntrega": null
}
```

### Obtener todos los envíos (GET)
```bash
GET /api/Envios
```

### Actualizar un envío (PUT)
```json
PUT /api/Envios/1
Content-Type: application/json

{
  "id": 1,
  "numeroSeguimiento": "ENV-2026-001",
  "cliente": "Juan Pérez",
  "origen": "Lima, Perú",
  "destino": "Santiago, Chile",
  "peso": 25.5,
  "tipoTransporte": "Marítimo",
  "estado": "En Tránsito",
  "fechaCreacion": "2026-02-15T10:00:00",
  "fechaEntrega": null
}
```

### Eliminar un envío (DELETE)
```bash
DELETE /api/Envios/1
```

## 📚 Documentación con Swagger

Accede a la documentación interactiva en:

```
http://localhost:5082/swagger
```

Desde Swagger puedes probar todos los endpoints directamente.

## 🏗️ Arquitectura del Proyecto

```
ApiDemo/
├── Controllers/
│   ├── EnviosController.cs    # Controlador con los endpoints CRUD
│   └── WeatherForecastController.cs
├── Models/
│   ├── Envio.cs                # Modelo de la entidad Envio
│   └── ApiDemoContext.cs       # DbContext de Entity Framework
├── Migrations/                 # Migraciones de la base de datos
├── Properties/
│   └── launchSettings.json
├── appsettings.json            # Configuración (cadena de conexión)
├── Program.cs                  # Punto de entrada de la aplicación
└── ApiDemo.csproj              # Archivo del proyecto
```

## 🧪 Códigos de Estado HTTP

| Código | Significado | Uso |
|--------|-------------|-----|
| 200 | OK | Operación exitosa (GET, PUT) |
| 201 | Created | Recurso creado (POST) |
| 204 | No Content | Actualización/eliminación exitosa |
| 400 | Bad Request | Datos incorrectos |
| 404 | Not Found | Recurso no encontrado |
| 500 | Internal Server Error | Error del servidor |

## 🔄 Entity Framework Core - Comandos Útiles

```bash
# Crear una nueva migración
dotnet ef migrations add NombreDeLaMigracion

# Aplicar migraciones a la BD
dotnet ef database update

# Eliminar la última migración
dotnet ef migrations remove

# Ver el SQL que se ejecutará
dotnet ef migrations script
```

## 👨‍💻 Autor

Anyelo Bustos - Desarrollado como proyecto de práctica técnica para entrevista.

## 📄 Licencia

Este proyecto es de uso educativo.
