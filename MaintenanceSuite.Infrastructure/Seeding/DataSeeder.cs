using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Enums;
using MaintenanceSuite.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSuite.Infrastructure.Seeding;

public class DataSeeder
{
    private readonly MaintenanceDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public DataSeeder(
        MaintenanceDbContext context,
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedDataAsync()
    {
        // Crear roles
        await CreateRolesAsync();

        // Crear usuario administrador
        await CreateAdminUserAsync();

        if (!await _context.Propietarios.AnyAsync())
        {
            // Propietarios
            var propietarios = new List<Propietario>
            {
                new() { DNI = "45678912", NombreCompleto = "Juan Carlos Mendoza", Telefono = "987654321", Email = "jcmendoza@email.com", Direccion = "Av. Los Álamos 123" },
                new() { DNI = "42156789", NombreCompleto = "María Elena Torres", Telefono = "987123456", Email = "metorres@email.com", Direccion = "Jr. Las Palmeras 456" },
                new() { DNI = "43789123", NombreCompleto = "Pedro Raúl Sánchez", Telefono = "912345678", Email = "prsanchez@email.com", Direccion = "Calle Los Pinos 789" },
                new() { DNI = "41234567", NombreCompleto = "Ana Patricia Flores", Telefono = "923456789", Email = "apflores@email.com", Direccion = "Jr. Las Rosas 234" },
                new() { DNI = "44567891", NombreCompleto = "Luis Miguel Castro", Telefono = "934567890", Email = "lmcastro@email.com", Direccion = "Av. Los Jazmines 567" }
            };

            await _context.Propietarios.AddRangeAsync(propietarios);
            await _context.SaveChangesAsync();

            // Mototaxis
            var mototaxis = new List<Mototaxi>
            {
                new() { Placa = "M1A-234", Marca = "Bajaj", Modelo = "RE 4S", Año = 2022, Kilometraje = 15000, Estado = EstadoMototaxi.Activo, FechaRegistro = DateTime.Now.AddMonths(-12), PropietarioId = propietarios[0].Id },
                new() { Placa = "M2B-567", Marca = "TVS", Modelo = "King", Año = 2023, Kilometraje = 8000, Estado = EstadoMototaxi.Activo, FechaRegistro = DateTime.Now.AddMonths(-10), PropietarioId = propietarios[0].Id },
                new() { Placa = "M3C-890", Marca = "Honda", Modelo = "TMX", Año = 2021, Kilometraje = 25000, Estado = EstadoMototaxi.EnMantenimiento, FechaRegistro = DateTime.Now.AddMonths(-18), PropietarioId = propietarios[1].Id },
                new() { Placa = "M4D-123", Marca = "Bajaj", Modelo = "RE 2S", Año = 2022, Kilometraje = 18000, Estado = EstadoMototaxi.Activo, FechaRegistro = DateTime.Now.AddMonths(-8), PropietarioId = propietarios[2].Id },
                new() { Placa = "M5E-456", Marca = "TVS", Modelo = "King Deluxe", Año = 2023, Kilometraje = 5000, Estado = EstadoMototaxi.Activo, FechaRegistro = DateTime.Now.AddMonths(-6), PropietarioId = propietarios[2].Id },
                new() { Placa = "M6F-789", Marca = "Honda", Modelo = "TMX Alpha", Año = 2021, Kilometraje = 30000, Estado = EstadoMototaxi.Inactivo, FechaRegistro = DateTime.Now.AddMonths(-24), PropietarioId = propietarios[3].Id },
                new() { Placa = "M7G-012", Marca = "Bajaj", Modelo = "RE 4S", Año = 2023, Kilometraje = 3000, Estado = EstadoMototaxi.Activo, FechaRegistro = DateTime.Now.AddMonths(-4), PropietarioId = propietarios[3].Id },
                new() { Placa = "M8H-345", Marca = "TVS", Modelo = "King", Año = 2022, Kilometraje = 12000, Estado = EstadoMototaxi.Activo, FechaRegistro = DateTime.Now.AddMonths(-9), PropietarioId = propietarios[4].Id },
                new() { Placa = "M9I-678", Marca = "Honda", Modelo = "TMX", Año = 2022, Kilometraje = 20000, Estado = EstadoMototaxi.EnMantenimiento, FechaRegistro = DateTime.Now.AddMonths(-11), PropietarioId = propietarios[4].Id },
                new() { Placa = "M0J-901", Marca = "Bajaj", Modelo = "RE 2S", Año = 2021, Kilometraje = 28000, Estado = EstadoMototaxi.Activo, FechaRegistro = DateTime.Now.AddMonths(-15), PropietarioId = propietarios[4].Id }
            };

            await _context.Mototaxis.AddRangeAsync(mototaxis);
            await _context.SaveChangesAsync();

            // Técnicos
            var tecnicos = new List<Tecnico>
            {
                new() { DNI = "46789123", NombreCompleto = "Roberto Martínez", Telefono = "945678912", Especialidad = "Mecánica", Disponible = true },
                new() { DNI = "43456789", NombreCompleto = "Carmen Rodríguez", Telefono = "956789123", Especialidad = "Electricidad", Disponible = true },
                new() { DNI = "45123678", NombreCompleto = "Jorge Paredes", Telefono = "967891234", Especialidad = "General", Disponible = false }
            };

            await _context.Tecnicos.AddRangeAsync(tecnicos);
            await _context.SaveChangesAsync();

            // Reportes
            var reportes = new List<Reporte>
            {
                new() {
                    Titulo = "Falla en el sistema eléctrico",
                    Descripcion = "Luces intermitentes y problemas con el arranque eléctrico",
                    FechaReporte = DateTime.Now.AddDays(-5),
                    Gravedad = GravedadReporte.Alta,
                    Estado = EstadoReporte.EnProceso,
                    MototaxiId = mototaxis[2].Id,
                    TecnicoAsignadoId = tecnicos[1].Id,
                    Fotos = new List<string>()
                },
                new() {
                    Titulo = "Ruido anormal en motor",
                    Descripcion = "Se escucha un golpeteo al acelerar",
                    FechaReporte = DateTime.Now.AddDays(-3),
                    Gravedad = GravedadReporte.Media,
                    Estado = EstadoReporte.Abierto,
                    MototaxiId = mototaxis[8].Id,
                    TecnicoAsignadoId = tecnicos[0].Id,
                    Fotos = new List<string>()
                },
                new() {
                    Titulo = "Desgaste de frenos",
                    Descripcion = "Los frenos están comenzando a rechinar",
                    FechaReporte = DateTime.Now.AddDays(-1),
                    Gravedad = GravedadReporte.Baja,
                    Estado = EstadoReporte.Abierto,
                    MototaxiId = mototaxis[5].Id,
                    Fotos = new List<string>()
                }
            };

            await _context.Reportes.AddRangeAsync(reportes);
            await _context.SaveChangesAsync();

            // Mantenimientos
            var mantenimientos = new List<Mantenimiento>
            {
                new() {
                    Tipo = TipoMantenimiento.Preventivo,
                    FechaProgramada = DateTime.Now.AddDays(-30),
                    FechaRealizada = DateTime.Now.AddDays(-29),
                    Costo = 150.00m,
                    Observaciones = "Cambio de aceite y filtros",
                    Estado = EstadoMantenimiento.Completado,
                    MototaxiId = mototaxis[0].Id,
                    TecnicoId = tecnicos[0].Id
                },
                new() {
                    Tipo = TipoMantenimiento.Correctivo,
                    FechaProgramada = DateTime.Now.AddDays(-15),
                    FechaRealizada = DateTime.Now.AddDays(-14),
                    Costo = 350.00m,
                    Observaciones = "Reparación del sistema de transmisión",
                    Estado = EstadoMantenimiento.Completado,
                    MototaxiId = mototaxis[1].Id,
                    TecnicoId = tecnicos[2].Id,
                },
                new() {
                    Tipo = TipoMantenimiento.Correctivo,
                    FechaProgramada = DateTime.Now.AddDays(-7),
                    FechaRealizada = DateTime.Now.AddDays(-6),
                    Costo = 250.00m,
                    Observaciones = "Cambio de pastillas de freno",
                    Estado = EstadoMantenimiento.Completado,
                    MototaxiId = mototaxis[3].Id,
                    TecnicoId = tecnicos[0].Id
                },
                new() {
                    Tipo = TipoMantenimiento.Correctivo,
                    FechaProgramada = DateTime.Now.AddDays(-2),
                    Costo = 450.00m,
                    Observaciones = "Reparación del sistema eléctrico",
                    Estado = EstadoMantenimiento.EnProceso,
                    MototaxiId = mototaxis[2].Id,
                    TecnicoId = tecnicos[1].Id,
                    Reporte = reportes[0]
                },
                new() {
                    Tipo = TipoMantenimiento.Preventivo,
                    FechaProgramada = DateTime.Now.AddDays(5),
                    Costo = 200.00m,
                    Observaciones = "Mantenimiento general programado",
                    Estado = EstadoMantenimiento.Programado,
                    MototaxiId = mototaxis[4].Id,
                    TecnicoId = tecnicos[2].Id
                }
            };

            await _context.Mantenimientos.AddRangeAsync(mantenimientos);
            await _context.SaveChangesAsync();
        }
    }

    private async Task CreateRolesAsync()
    {
        string[] roleNames = { "Administrador", "Tecnico", "Supervisor" };

        foreach (var roleName in roleNames)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }

    private async Task CreateAdminUserAsync()
    {
        var adminEmail = "admin@maintenance.com";
        var adminPassword = "Admin123*";

        var adminUser = await _userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(adminUser, adminPassword);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(adminUser, "Administrador");
            }
        }
    }
}