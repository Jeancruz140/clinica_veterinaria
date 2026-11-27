namespace clinica_veterinaria.Models
{
    public interface IGestionar<T>: IConsultar<T> where T : class
    {
        void Crear(T entidad);
        void Actualizar(T entidad);
        void CambiarEstado(int id);
    }
}
