using ControleEnvios.Modals;

namespace ControleEnvios.Dtos
{
    public class ProdutoReadDto : ProdutoCreatedDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        public ProdutoReadDto() { }
        public ProdutoReadDto(Produto produto)
        {
            Id = produto.Id;
            Nome = produto.Nome;
            CreatedAt = produto.CreatedAt;
            Valor = produto.Valor;
            Peso = produto.Peso;
        }
    }
}
