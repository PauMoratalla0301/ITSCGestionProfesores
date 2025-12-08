using AutoMapper;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Server.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Alumno mappings
            CreateMap<Alumno, AlumnoDTO>()
                .ForMember(dest => dest.FechaCreacion, opt => opt.MapFrom(src => src.FechaCreacion))
                .ForMember(dest => dest.FechaModificacion, opt => opt.MapFrom(src => src.FechaModificacion))
                .ReverseMap()
                .ForMember(dest => dest.FechaCreacion, opt => opt.Ignore())
                .ForMember(dest => dest.FechaModificacion, opt => opt.Ignore());

            CreateMap<AlumnoCreateDTO, Alumno>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.FechaCreacion, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.FechaModificacion, opt => opt.Ignore())
                .ForMember(dest => dest.Activo, opt => opt.MapFrom(_ => true));

            CreateMap<AlumnoUpdateDTO, Alumno>()
                .ForMember(dest => dest.FechaModificacion, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.FechaCreacion, opt => opt.Ignore())
                .ForMember(dest => dest.Activo, opt => opt.Ignore());

            // Nota mappings
            CreateMap<Nota, NotaDTO>()
                .ReverseMap();

            CreateMap<NotaCreateDTO, Nota>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.FechaRegistro, opt => opt.MapFrom(_ => DateTime.Now));

            CreateMap<NotaUpdateDTO, Nota>()
                .ForMember(dest => dest.AlumnoId, opt => opt.Ignore())
                .ForMember(dest => dest.EvaluacionId, opt => opt.Ignore())
                .ForMember(dest => dest.FechaRegistro, opt => opt.Ignore());

            // Asistencia mappings
            CreateMap<Asistencia, AsistenciaDTO>()
                .ReverseMap();

            CreateMap<AsistenciaCreateDTO, Asistencia>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<AsistenciaUpdateDTO, Asistencia>()
                .ForMember(dest => dest.AlumnoId, opt => opt.Ignore())
                .ForMember(dest => dest.ClaseId, opt => opt.Ignore())
                .ForMember(dest => dest.Fecha, opt => opt.Ignore());

            // Otras entidades
            CreateMap<Asignatura, AsignaturaDTO>()
                .ReverseMap();

            CreateMap<Evaluacion, EvaluacionDTO>()
                .ReverseMap();

            CreateMap<Clase, ClaseDTO>()
                .ReverseMap();
        }
    }
}