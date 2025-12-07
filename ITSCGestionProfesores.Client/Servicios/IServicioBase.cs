namespace ITSCGestionProfesores.Client.Servicios
{
    public interface IServicioBase<T>
    {
        Task<HttpRespuesta<List<T>>> GetAll();
        Task<HttpRespuesta<T>> GetById(int id);
        Task<HttpRespuesta<int>> Create(T entidad);
        Task<HttpRespuesta<bool>> Update(int id, T entidad);
        Task<HttpRespuesta<bool>> Delete(int id);
        Task<HttpRespuesta<bool>> Existe(int id);
    }
}