using ControleEnvios.Modals;

namespace ControleEnvios.Repository
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly Supabase.Client _client;
        public ProdutoRepository(Supabase.Client client)
        {
            _client = client;
        }
        public async Task<List<Produto>> GetAll()
        {
            return (await _client.From<Produto>().Get()).Models;
        }
        public async Task<Produto?> GetById(int id)
        {
            var produto = await _client.From<Produto>().Where(p => p.Id == id).Get();
            return produto.Models.FirstOrDefault();
        }
        public async Task<Produto> Insert(Produto produto)
        {
            var createdProduto = await _client.From<Produto>().Insert(produto);
            return createdProduto.Models.FirstOrDefault() ?? throw new InvalidOperationException("Insert não retornou nenhum Produto.");
        }
        public async Task<Produto?> Update(Produto produto, int id)
        {
            var updatedProduto = await _client.From<Produto>().Where(p => p.Id == id).Update(produto);
            return updatedProduto.Models.FirstOrDefault();
        }
        public async Task<bool> Delete(int id)
        {
            await _client.From<Produto>().Where(p => p.Id == id).Delete();
            return true;
        }
    }
}
