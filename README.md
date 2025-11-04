# Sistema de Gestión de Mantenimiento de Mototaxis

Sistema web completo para la gestión de mantenimientos de mototaxis, desarrollado con .NET 9.

## Características Principales

- **Gestión de Mototaxis**
  - Registro y seguimiento de mototaxis
  - Asignación de propietarios
  - Control de estado y disponibilidad

- **Programación de Mantenimientos**
  - Mantenimientos preventivos y correctivos
  - Calendario de mantenimientos
  - Asignación de técnicos
  - Control de estados y seguimiento

- **Sistema de Reportes**
  - Reportes detallados con fotografías
  - Diferentes niveles de gravedad
  - Seguimiento del estado de los reportes
  - Historial completo por mototaxi

- **Gestión de Técnicos**
  - Registro de técnicos
  - Control de disponibilidad
  - Asignación a mantenimientos
  - Seguimiento de carga de trabajo

## Tecnologías Utilizadas

- .NET 9
- Entity Framework Core
- Identity para autenticación
- SQL Server
- Bootstrap 5
- DataTables
- Chart.js
- Sweet Alert 2
- Toastr

## Arquitectura

El proyecto está organizado en una arquitectura limpia con las siguientes capas:

- **MaintenanceSuite.Domain**: Entidades y lógica de negocio
- **MaintenanceSuite.Infrastructure**: Acceso a datos y servicios externos
- **MaintenanceSuite.Web**: Interfaz de usuario y APIs

## Instalación

1. Clonar el repositorio
```bash
git clone https://github.com/Santiago-Adm/Gestion_Mantenimiento.git
```

2. Restaurar paquetes NuGet
```bash
dotnet restore
```

3. Actualizar la base de datos
```bash
dotnet ef database update
```

4. Ejecutar la aplicación
```bash
dotnet run --project MaintenanceSuite.Web
```

## Características de Seguridad

- Autenticación basada en Identity
- Roles de usuario (Administrador, Supervisor, Usuario)
- Autorización por roles
- Protección contra CSRF
- Validación de modelos

## Licencia

Este proyecto está licenciado bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para más detalles.