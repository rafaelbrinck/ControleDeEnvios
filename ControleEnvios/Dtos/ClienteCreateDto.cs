using Supabase.Postgrest.Attributes;

namespace ControleEnvios.Dtos
{
    public class ClienteCreateDto
    {
        public int? Id { get; set; }

        public string? Nome { get; set; }

        public string? Cep { get; set; }

        public int Numero { get; set; }

        public string? Complemento { get; set; }

        public string? Telefone { get; set; }
    }
}
