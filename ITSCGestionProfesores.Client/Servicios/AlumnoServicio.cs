using System.Net.Http.Json;
using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public class AlumnoService : IAlumnoService
    {
        private readonly HttpClient _http;
        private readonly string _apiBase = "api/alumnos";

        public AlumnoService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<AlumnoDTO>> GetAlumnos()
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ResponseDTO<List<AlumnoDTO>>>($"{_apiBase}");
                return response?.Data ?? new List<AlumnoDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener alumnos: {ex.Message}");
                return new List<AlumnoDTO>();
            }
        }

        public async Task<AlumnoDTO> GetAlumno(int id)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ResponseDTO<AlumnoDTO>>($"{_apiBase}/{id}");
                return response?.Data ?? new AlumnoDTO();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener alumno: {ex.Message}");
                return new AlumnoDTO();
            }
        }

        public async Task<ResponseDTO<AlumnoDTO>> CreateAlumno(AlumnoCreateDTO alumno)
        {
            try
            {
                var response = await _http.PostAsJsonAsync($"{_apiBase}", alumno);
                return await response.Content.ReadFromJsonAsync<ResponseDTO<AlumnoDTO>>()
                    ?? new ResponseDTO<AlumnoDTO> { Success = false, Message = "Error en la respuesta" };
            }
            catch (Exception ex)
            {
                return new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO<AlumnoDTO>> UpdateAlumno(int id, AlumnoUpdateDTO alumno)
        {
            try
            {
                var response = await _http.PutAsJsonAsync($"{_apiBase}/{id}", alumno);
                return await response.Content.ReadFromJsonAsync<ResponseDTO<AlumnoDTO>>()
                    ?? new ResponseDTO<AlumnoDTO> { Success = false, Message = "Error en la respuesta" };
            }
            catch (Exception ex)
            {
                return new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<bool> DeleteAlumno(int id)
        {
            try
            {
                var response = await _http.DeleteAsync($"{_apiBase}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar alumno: {ex.Message}");
                return false;
            }
        }

        //public async Task<List<AlumnoDTO>> GetAlumnosByAsignatura(int asignaturaId)
        //{
        //    try
        //    {
        //        var response = await _http.GetFromJsonAsync<ResponseDTO<List<AlumnoDTO>>>($"{_apiBase}/asignatura/{asignaturaId}");
        //        return response?.Data ?? new List<AlumnoDTO>();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error al obtener alumnos por asignatura: {ex.Message}");
        //        return new List<AlumnoDTO>();
        //    }
        //}
        public async Task<List<AlumnoDTO>> GetAlumnosByAsignatura(int asignaturaId)
        {
            try
            {
                Console.WriteLine($"🔍 GetAlumnosByAsignatura llamado para: {asignaturaId}");

                // TEMPORAL: Para hacer funcionar la toma de asistencia AHORA
                // 1. Obtener todos los alumnos
                var todosAlumnos = await GetAlumnos();

                // 2. Si hay alumnos, devolverlos (temporal)
                if (todosAlumnos.Any())
                {
                    Console.WriteLine($"✅ Devolviendo {todosAlumnos.Count} alumnos (temporal)");
                    return todosAlumnos;
                }

                // 3. Datos de prueba si no hay alumnos
                Console.WriteLine("⚠️ Usando datos de prueba");
                return new List<AlumnoDTO>
                {
                new() {
                       Id = 1,
                       CUIL = "634836487",
                       Apellido = "ALMADA",
                       Nombre = "FLORENCIA",
                       Edad = 28,
                       Sexo = "FEMENINO",
                       Provincia = "CORDOBA",
                       FechaNacimiento = new DateTime(2000, 9, 21)
                      }
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                return new List<AlumnoDTO>();
            }
        }

        public async Task<List<AlumnoDTO>> SearchAlumnos(string searchTerm)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ResponseDTO<List<AlumnoDTO>>>($"{_apiBase}/search/{searchTerm}");
                return response?.Data ?? new List<AlumnoDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al buscar alumnos: {ex.Message}");
                return new List<AlumnoDTO>();
            }
        }
    }
}