using ControleEnvios.Modals;

namespace ControleEnvios.Repository
{
    public interface IProdutoRepository
    {
        Task<List<Produto>> GetAll();
        Task<Produto> GetById(int id);

    }
}
