using System.Net.Http.Json;
using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public class AsistenciaService : IAsistenciaService
    {
        private readonly HttpClient _http;
        private readonly string _apiBase = "api/asistencias";

        public AsistenciaService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<AsistenciaDTO>> GetAsistencias()
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<AsistenciaDTO>>>($"{_apiBase}");
            return response?.Data ?? new List<AsistenciaDTO>();
        }

        public async Task<AsistenciaDTO> GetAsistencia(int id)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<AsistenciaDTO>>($"{_apiBase}/{id}");
            return response?.Data ?? new AsistenciaDTO();
        }

        public async Task<ResponseDTO<AsistenciaDTO>> CreateAsistencia(AsistenciaCreateDTO asistencia)
        {
            var response = await _http.PostAsJsonAsync($"{_apiBase}", asistencia);
            return await response.Content.ReadFromJsonAsync<ResponseDTO<AsistenciaDTO>>()
                ?? new ResponseDTO<AsistenciaDTO> { Success = false, Message = "Error en la respuesta" };
        }

        public async Task<ResponseDTO<AsistenciaDTO>> UpdateAsistencia(int id, AsistenciaUpdateDTO asistencia)
        {
            var response = await _http.PutAsJsonAsync($"{_apiBase}/{id}", asistencia);
            return await response.Content.ReadFromJsonAsync<ResponseDTO<AsistenciaDTO>>()
                ?? new ResponseDTO<AsistenciaDTO> { Success = false, Message = "Error en la respuesta" };
        }

        public async Task<bool> DeleteAsistencia(int id)
        {
            var response = await _http.DeleteAsync($"{_apiBase}/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<AsistenciaDTO>> GetAsistenciasByClase(int claseId)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<AsistenciaDTO>>>($"{_apiBase}/clase/{claseId}");
            return response?.Data ?? new List<AsistenciaDTO>();
        }

        public async Task<List<AsistenciaDTO>> GetAsistenciasByAlumno(int alumnoId)
        {
            var response = await _http.GetFromJsonAsync<ResponseDTO<List<AsistenciaDTO>>>($"{_apiBase}/alumno/{alumnoId}");
            return response?.Data ?? new List<AsistenciaDTO>();
        }

        public async Task<ResponseDTO<List<AsistenciaDTO>>> CreateMultipleAsistencias(List<AsistenciaCreateDTO> asistencias)
        {
            var response = await _http.PostAsJsonAsync($"{_apiBase}/multiple", asistencias);
            return await response.Content.ReadFromJsonAsync<ResponseDTO<List<AsistenciaDTO>>>()
                ?? new ResponseDTO<List<AsistenciaDTO>> { Success = false, Message = "Error en la respuesta" };
        }
    }
}