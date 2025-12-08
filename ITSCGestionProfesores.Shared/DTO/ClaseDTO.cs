namespace ITSCGestionProfesores.Shared.DTO
{
    public class ClaseDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string? Observaciones { get; set; }
        public string Aula { get; set; } = string.Empty;
        public int AsignaturaId { get; set; }
        public string AsignaturaNombre { get; set; } = string.Empty;
        public int ProfesorId { get; set; }
        public string ProfesorNombre { get; set; } = string.Empty;
        public int? Folio { get; set; }
        public int? NumeroClase { get; set; }
    }
}