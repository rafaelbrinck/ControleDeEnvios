using ControleEnvios.Modals;
namespace ControleEnvios.Repository
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> GetAll();
        Task<Cliente?> GetById(int id);
        void Delete(int id);
        Task<Cliente> Update(Cliente cliente);
        Task<Cliente> Insert(Cliente cliente);
    }
}
