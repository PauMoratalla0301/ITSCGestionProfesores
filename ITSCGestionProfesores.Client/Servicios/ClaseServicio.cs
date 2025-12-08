using System.Net.Http.Json;
using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public class ClaseService : IClaseService
    {
        private readonly HttpClient _http;
        private readonly string _apiBase = "api/clases";

        public ClaseService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ClaseDTO>> GetClases()
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<ClaseDTO>>>($"{_apiBase}");
            return response?.Data ?? new List<ClaseDTO>();
        }

        public async Task<ClaseDTO> GetClase(int id)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<ClaseDTO>>($"{_apiBase}/{id}");
            return response?.Data ?? new ClaseDTO();
        }

        public async Task<List<ClaseDTO>> GetClasesByAsignatura(int asignaturaId)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<ClaseDTO>>>($"{_apiBase}/asignatura/{asignaturaId}");
            return response?.Data ?? new List<ClaseDTO>();
        }

        public async Task<List<ClaseDTO>> GetClasesByFecha(DateTime fecha)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<ClaseDTO>>>($"{_apiBase}/fecha/{fecha:yyyy-MM-dd}");
            return response?.Data ?? new List<ClaseDTO>();
        }

        public async Task<List<ClaseDTO>> GetClasesByProfesor(int profesorId)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<ClaseDTO>>>($"{_apiBase}/profesor/{profesorId}");
            return response?.Data ?? new List<ClaseDTO>();
        }
    }
}