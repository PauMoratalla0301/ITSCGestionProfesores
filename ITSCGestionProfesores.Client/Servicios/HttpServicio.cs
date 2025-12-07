// HttpServicio.cs
using System.Text;
using System.Text.Json;

namespace ITSCGestionProfesores.Client.Servicios
{
    public class HttpServicio : IHttpServicio
    {
        private readonly HttpClient _http;

        public HttpServicio(HttpClient http)
        {
            _http = http;
        }

        public async Task<HttpRespuesta<T>> Get<T>(string url)
        {
            try
            {
                var response = await _http.GetAsync(url);
                return await ProcesarRespuesta<T>(response);
            }
            catch (Exception ex)
            {
                return new HttpRespuesta<T>(default, true, null, ex.Message);
            }
        }

        public async Task<HttpRespuesta<object>> Post<T>(string url, T entidad)
        {
            try
            {
                var enviarJson = JsonSerializer.Serialize(entidad);
                var enviarContent = new StringContent(enviarJson, Encoding.UTF8, "application/json");

                var response = await _http.PostAsync(url, enviarContent);
                return await ProcesarRespuesta<object>(response);
            }
            catch (Exception ex)
            {
                return new HttpRespuesta<object>(default, true, null, ex.Message);
            }
        }

        public async Task<HttpRespuesta<object>> Put<T>(string url, T entidad)
        {
            try
            {
                var enviarJson = JsonSerializer.Serialize(entidad);
                var enviarContent = new StringContent(enviarJson, Encoding.UTF8, "application/json");

                var response = await _http.PutAsync(url, enviarContent);
                return await ProcesarRespuesta<object>(response);
            }
            catch (Exception ex)
            {
                return new HttpRespuesta<object>(default, true, null, ex.Message);
            }
        }

        public async Task<HttpRespuesta<object>> Delete(string url)
        {
            try
            {
                var response = await _http.DeleteAsync(url);
                return await ProcesarRespuesta<object>(response);
            }
            catch (Exception ex)
            {
                return new HttpRespuesta<object>(default, true, null, ex.Message);
            }
        }

        private async Task<HttpRespuesta<T>> ProcesarRespuesta<T>(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                var respuesta = await DesSerializar<T>(response);
                return new HttpRespuesta<T>(respuesta, false, response);
            }
            else
            {
                return new HttpRespuesta<T>(default, true, response);
            }
        }

        private async Task<T?> DesSerializar<T>(HttpResponseMessage response)
        {
            var respuestaStr = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(respuestaStr,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}