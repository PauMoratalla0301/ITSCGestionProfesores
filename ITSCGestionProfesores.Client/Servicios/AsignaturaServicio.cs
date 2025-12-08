using System.Net.Http.Json;
using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public class AsignaturaService : IAsignaturaService
    {
        private readonly HttpClient _http;
        private readonly string _apiBase = "api/asignaturas";

        public AsignaturaService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<AsignaturaDTO>> GetAsignaturas()
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<AsignaturaDTO>>>($"{_apiBase}");
            return response?.Data ?? new List<AsignaturaDTO>();
        }

        public async Task<AsignaturaDTO> GetAsignatura(int id)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<AsignaturaDTO>>($"{_apiBase}/{id}");
            return response?.Data ?? new AsignaturaDTO();
        }

        public async Task<List<AsignaturaDTO>> GetAsignaturasByProfesor(int profesorId)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<AsignaturaDTO>>>($"{_apiBase}/profesor/{profesorId}");
            return response?.Data ?? new List<AsignaturaDTO>();
        }
    }
}
