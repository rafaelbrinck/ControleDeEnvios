using ControleEnvios.Modals;

namespace ControleEnvios.Repository
{
    public interface IProdutoRepository
    {
        Task<List<Produto>> GetAll();
        Task<Produto?> GetById(int id);
        Task<bool> Delete(int id);
        Task<Produto?> Update(Produto produto, int id);
        Task<Produto> Insert(Produto produto);
    }
}
