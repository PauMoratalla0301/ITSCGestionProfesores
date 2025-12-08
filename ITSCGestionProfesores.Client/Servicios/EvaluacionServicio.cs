using System.Net.Http.Json;
using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public class EvaluacionService : IEvaluacionService
    {
        private readonly HttpClient _http;
        private readonly string _apiBase = "api/evaluaciones";

        public EvaluacionService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<EvaluacionDTO>> GetEvaluaciones()
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<EvaluacionDTO>>>($"{_apiBase}");
            return response?.Data ?? new List<EvaluacionDTO>();
        }

        public async Task<EvaluacionDTO> GetEvaluacion(int id)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<EvaluacionDTO>>($"{_apiBase}/{id}");
            return response?.Data ?? new EvaluacionDTO();
        }

        public async Task<List<EvaluacionDTO>> GetEvaluacionesByAsignatura(int asignaturaId)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<EvaluacionDTO>>>($"{_apiBase}/asignatura/{asignaturaId}");
            return response?.Data ?? new List<EvaluacionDTO>();
        }

        public async Task<List<EvaluacionDTO>> GetEvaluacionesByTipo(int tipoEvaluacionId)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<EvaluacionDTO>>>($"{_apiBase}/tipo/{tipoEvaluacionId}");
            return response?.Data ?? new List<EvaluacionDTO>();
        }

        public async Task<List<TipoEvaluacionDTO>> GetTiposEvaluacion()
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<TipoEvaluacionDTO>>>($"{_apiBase}/tipos");
            return response?.Data ?? new List<TipoEvaluacionDTO>();
        }
    }
}
