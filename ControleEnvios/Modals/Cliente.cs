using ControleEnvios.Dtos;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace ControleEnvios.Modals
{
    [Table("Cliente")]
    public class Cliente : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("nome")]
        public string? Nome { get; set; }

        [Column("cep")]
        public string? Cep { get; set; }

        [Column("numero")]
        public int Numero {  get; set; }

        [Column("complemento")]
        public string? Complemento { get; set; }

        [Column("telefone")]
        public string? Telefone { get; set; }

        [Column("created_at")]
        public DateTime DataCriacao { get; set; }
        
    }
}
