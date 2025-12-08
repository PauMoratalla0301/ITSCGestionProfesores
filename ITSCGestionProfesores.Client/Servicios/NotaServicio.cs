using System.Net.Http.Json;
using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public class NotaService : INotaService
    {
        private readonly HttpClient _http;
        private readonly string _apiBase = "api/nota";

        public NotaService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<NotaDTO>> GetNotas()
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ResponseDTO<List<NotaDTO>>>($"{_apiBase}");
                return response?.Data ?? new List<NotaDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener notas: {ex.Message}");
                return new List<NotaDTO>();
            }
        }

        public async Task<NotaDTO> GetNota(int id)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ResponseDTO<NotaDTO>>($"{_apiBase}/{id}");
                return response?.Data ?? new NotaDTO();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener nota: {ex.Message}");
                return new NotaDTO();
            }
        }

        public async Task<ResponseDTO<NotaDTO>> CreateNota(NotaCreateDTO nota)
        {
            try
            {
                var response = await _http.PostAsJsonAsync($"{_apiBase}", nota);
                return await response.Content.ReadFromJsonAsync<ResponseDTO<NotaDTO>>()
                    ?? new ResponseDTO<NotaDTO> { Success = false, Message = "Error en la respuesta" };
            }
            catch (Exception ex)
            {
                return new ResponseDTO<NotaDTO>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO<NotaDTO>> UpdateNota(int id, NotaUpdateDTO nota)
        {
            try
            {
                var response = await _http.PutAsJsonAsync($"{_apiBase}/{id}", nota);
                return await response.Content.ReadFromJsonAsync<ResponseDTO<NotaDTO>>()
                    ?? new ResponseDTO<NotaDTO> { Success = false, Message = "Error en la respuesta" };
            }
            catch (Exception ex)
            {
                return new ResponseDTO<NotaDTO>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<bool> DeleteNota(int id)
        {
            try
            {
                var response = await _http.DeleteAsync($"{_apiBase}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar nota: {ex.Message}");
                return false;
            }
        }

        public async Task<List<NotaDTO>> GetNotasByAlumno(int alumnoId)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ResponseDTO<List<NotaDTO>>>($"{_apiBase}/alumno/{alumnoId}");
                return response?.Data ?? new List<NotaDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener notas por alumno: {ex.Message}");
                return new List<NotaDTO>();
            }
        }

        public async Task<List<NotaDTO>> GetNotasByAsignatura(int asignaturaId)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ResponseDTO<List<NotaDTO>>>($"{_apiBase}/asignatura/{asignaturaId}");
                return response?.Data ?? new List<NotaDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener notas por asignatura: {ex.Message}");
                return new List<NotaDTO>();
            }
        }

        public async Task<List<NotaDTO>> GetNotasByEvaluacion(int evaluacionId)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ResponseDTO<List<NotaDTO>>>($"{_apiBase}/evaluacion/{evaluacionId}");
                return response?.Data ?? new List<NotaDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener notas por evaluación: {ex.Message}");
                return new List<NotaDTO>();
            }
        }

        public async Task<List<NotaDTO>> GetNotasByAlumnoAsignatura(int alumnoId, int asignaturaId)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<ResponseDTO<List<NotaDTO>>>($"{_apiBase}/alumno/{alumnoId}/asignatura/{asignaturaId}");
                return response?.Data ?? new List<NotaDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener notas por alumno y asignatura: {ex.Message}");
                return new List<NotaDTO>();
            }
        }

        public async Task<ResponseDTO<NotaDTO>> CreateOrUpdateNota(NotaCreateDTO nota)
        {
            try
            {
                // Primero buscar si ya existe una nota para este alumno y evaluación
                var notasExistentes = await GetNotasByEvaluacion(nota.EvaluacionId);
                var notaExistente = notasExistentes.FirstOrDefault(n => n.AlumnoId == nota.AlumnoId);

                if (notaExistente != null)
                {
                    // Actualizar nota existente
                    return await UpdateNota(notaExistente.Id, new NotaUpdateDTO
                    {
                        Valor = nota.Valor,
                        Observaciones = nota.Observaciones,
                        EsTrabajoPractico = nota.EsTrabajoPractico
                    });
                }
                else
                {
                    // Crear nueva nota
                    return await CreateNota(nota);
                }
            }
            catch (Exception ex)
            {
                return new ResponseDTO<NotaDTO>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO<List<NotaDTO>>> CreateMultipleNotas(List<NotaCreateDTO> notas)
        {
            try
            {
                var response = await _http.PostAsJsonAsync($"{_apiBase}/bulk", notas);
                return await response.Content.ReadFromJsonAsync<ResponseDTO<List<NotaDTO>>>()
                    ?? new ResponseDTO<List<NotaDTO>> { Success = false, Message = "Error en la respuesta" };
            }
            catch (Exception ex)
            {
                return new ResponseDTO<List<NotaDTO>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}
