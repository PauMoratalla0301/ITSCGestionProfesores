namespace ITSCGestionProfesores.Shared.DTO
{
    public class AsignaturaDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public int CargaHoraria { get; set; }
        public string? Descripcion { get; set; }
        public int ProfesorId { get; set; }
        public string ProfesorNombre { get; set; } = string.Empty;
    }
}