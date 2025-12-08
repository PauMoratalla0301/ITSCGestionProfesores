using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public interface IAlumnoService
    {
        Task<List<AlumnoDTO>> GetAlumnos();
        Task<AlumnoDTO> GetAlumno(int id);
        Task<ResponseDTO<AlumnoDTO>> CreateAlumno(AlumnoCreateDTO alumno);
        Task<ResponseDTO<AlumnoDTO>> UpdateAlumno(int id, AlumnoUpdateDTO alumno);
        Task<bool> DeleteAlumno(int id);
        Task<List<AlumnoDTO>> GetAlumnosByAsignatura(int asignaturaId);
        Task<List<AlumnoDTO>> SearchAlumnos(string searchTerm);
    }
}