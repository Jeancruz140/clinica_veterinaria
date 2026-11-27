namespace clinica_veterinaria.Models
{
    public interface IConsultar<T> where T : class
    {
        List<T> ConsultarTodos();
        T? ConsultarId(int id);
    }
}
