using ControleEnvios.Modals;

namespace ControleEnvios.Dtos
{
    public class ClienteReadDto : ClienteCreateDto
    {
        public new int Id { get; set; }
        public DateTime DataCriacao { get; set; }

        public ClienteReadDto() { }

        public ClienteReadDto(Cliente cliente)
        {
            Id = cliente.Id;
            Nome = cliente.Nome;
            Cep = cliente.Cep;
            Numero = cliente.Numero;
            Complemento = cliente.Complemento;
            Telefone = cliente.Telefone;
            DataCriacao = cliente.DataCriacao;
        }
    }
}
