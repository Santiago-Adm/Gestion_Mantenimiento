using AutoMapper;
using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Enums;
using MaintenanceSuite.Web.DTOs;

namespace MaintenanceSuite.Web.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Mototaxi, MototaxiDTO>()
            .ForMember(dest => dest.NombrePropietario, 
                      opt => opt.MapFrom(src => src.Propietario.NombreCompleto));

        CreateMap<CreateMototaxiDTO, Mototaxi>()
            .ForMember(dest => dest.FechaRegistro, 
                      opt => opt.MapFrom(src => DateTime.Now));

        CreateMap<UpdateMototaxiDTO, Mototaxi>();
        CreateMap<Mototaxi, UpdateMototaxiDTO>();

        CreateMap<Propietario, PropietarioDTO>()
            .ForMember(dest => dest.CantidadMototaxis,
                      opt => opt.MapFrom(src => src.Mototaxis.Count));

        CreateMap<CreatePropietarioDTO, Propietario>();
        CreateMap<UpdatePropietarioDTO, Propietario>();
        CreateMap<Propietario, UpdatePropietarioDTO>();

        CreateMap<Tecnico, TecnicoDTO>()
            .ForMember(dest => dest.MantenimientosCount,
                      opt => opt.MapFrom(src => src.Mantenimientos.Count))
            .ForMember(dest => dest.ReportesCount,
                      opt => opt.MapFrom(src => src.ReportesAsignados.Count));

        CreateMap<CreateTecnicoDTO, Tecnico>();
        CreateMap<UpdateTecnicoDTO, Tecnico>();
        CreateMap<Tecnico, UpdateTecnicoDTO>();

        CreateMap<Mantenimiento, MantenimientoDTO>()
            .ForMember(dest => dest.MototaxiPlaca,
                      opt => opt.MapFrom(src => src.Mototaxi.Placa))
            .ForMember(dest => dest.TecnicoNombre,
                      opt => opt.MapFrom(src => src.Tecnico.NombreCompleto));

        CreateMap<CreateMantenimientoDTO, Mantenimiento>()
            .ForMember(dest => dest.Estado,
                      opt => opt.MapFrom(src => EstadoMantenimiento.Programado));

        CreateMap<UpdateMantenimientoDTO, Mantenimiento>();
        CreateMap<Mantenimiento, UpdateMantenimientoDTO>();

        CreateMap<Reporte, ReporteDTO>()
            .ForMember(dest => dest.MototaxiPlaca,
                      opt => opt.MapFrom(src => src.Mototaxi.Placa))
            .ForMember(dest => dest.PropietarioNombre,
                      opt => opt.MapFrom(src => src.Mototaxi.Propietario.NombreCompleto))
            .ForMember(dest => dest.TecnicoNombre,
                      opt => opt.MapFrom(src => src.TecnicoAsignado != null ? 
                                              src.TecnicoAsignado.NombreCompleto : null));

        CreateMap<CreateReporteDTO, Reporte>()
            .ForMember(dest => dest.FechaReporte,
                      opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.Estado,
                      opt => opt.MapFrom(src => EstadoReporte.Abierto))
            .ForMember(dest => dest.Fotos,
                      opt => opt.Ignore());

        CreateMap<UpdateReporteDTO, Reporte>()
            .ForMember(dest => dest.Titulo,
                      opt => opt.Ignore())
            .ForMember(dest => dest.Descripcion,
                      opt => opt.Ignore())
            .ForMember(dest => dest.FechaReporte,
                      opt => opt.Ignore())
            .ForMember(dest => dest.Gravedad,
                      opt => opt.Ignore())
            .ForMember(dest => dest.Fotos,
                      opt => opt.Ignore())
            .ForMember(dest => dest.MototaxiId,
                      opt => opt.Ignore());
    }
}