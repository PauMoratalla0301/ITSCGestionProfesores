namespace ITSCGestionProfesores.Client.Servicios
{
    public class HttpRespuesta<T>
    {
        public T? Respuesta { get; }
        public bool Error { get; }
        public HttpResponseMessage? HttpResponseMessage { get; }
        public string? MensajeError { get; }

        public HttpRespuesta(T? respuesta, bool error, HttpResponseMessage? httpResponseMessage, string? mensajeError = null)
        {
            Respuesta = respuesta;
            Error = error;
            HttpResponseMessage = httpResponseMessage;
            MensajeError = mensajeError;
        }

        public bool Exitoso => !Error;
        public int? CodigoEstado => HttpResponseMessage?.StatusCode != null ? (int)HttpResponseMessage.StatusCode : null;

        public string? ObtenerMensajeError()
        {
            if (!string.IsNullOrEmpty(MensajeError))
                return MensajeError;

            if (HttpResponseMessage != null && !HttpResponseMessage.IsSuccessStatusCode)
                return $"Error HTTP: {(int)HttpResponseMessage.StatusCode} - {HttpResponseMessage.ReasonPhrase}";

            return "Error desconocido";
        }
    }
}