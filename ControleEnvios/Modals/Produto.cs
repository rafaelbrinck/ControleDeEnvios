using ControleEnvios.Dtos;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace ControleEnvios.Modals
{
    [Table("Produtos")]
    public class Produto : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("nome")]
        public string? Nome { get; set; }

        [Column("valor")]
        public decimal Valor { get; set; }

        [Column("peso")]
        public decimal Peso { get; set; }


        public void UpdateDados(ProdutoCreatedDto dto)
        {
            Nome = dto.Nome;
            Valor = dto.Valor;
            Peso = dto.Peso;
        }
    }
}
