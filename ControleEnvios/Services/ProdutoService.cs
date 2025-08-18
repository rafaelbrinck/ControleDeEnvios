using ControleEnvios.Dtos;
using ControleEnvios.Modals;
using ControleEnvios.Repository;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ControleEnvios.Services
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _prodRepo;

        public ProdutoService(IProdutoRepository prodRepo)
        {
            _prodRepo = prodRepo;
        }
        
        public async Task<List<ProdutoReadDto>> GetAll()
        {
            var produtos = await _prodRepo.GetAll();
            List<ProdutoReadDto> produtosTransformados = produtos.Select(prod => new ProdutoReadDto(prod)).ToList();
            return produtosTransformados;
        }

        public async Task<ProdutoReadDto?> GetById(int id)
        {
            var produto = await _prodRepo.GetById(id);
            if (produto == null) return null;
            ProdutoReadDto produtoTransformado = new ProdutoReadDto(produto!);
            return produtoTransformado;
        }

        public async Task<bool> Delete(int id)
        {
            return await _prodRepo.Delete(id);
        }

        public async Task<ProdutoReadDto?> Update(ProdutoCreatedDto produto, int id)
        {
            var produtoBase = await _prodRepo.GetById(id);
            if (produtoBase == null) return null;

            produtoBase.UpdateDados(produto);

            var updatedProduto = await _prodRepo.Update(produtoBase, id);

            if (updatedProduto == null)
                throw new InvalidOperationException("Produto not found or could not be updated.");
            ProdutoReadDto clienteAtualizado = new ProdutoReadDto(updatedProduto);
            return clienteAtualizado;
        }

        public async Task<ProdutoReadDto> Insert(Produto produto)
        {
            var produtoInserido = await _prodRepo.Insert(produto);
            return new ProdutoReadDto(produtoInserido);
        }

    }
}
