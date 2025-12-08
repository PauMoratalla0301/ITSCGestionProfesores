namespace ITSCGestionProfesores.Shared.DTO
{
    public class EvaluacionDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string? Descripcion { get; set; }
        public int TipoEvaluacionId { get; set; }
        public string TipoEvaluacionNombre { get; set; } = string.Empty;
        public int AsignaturaId { get; set; }
        public string? Folio { get; set; }
    }
}
