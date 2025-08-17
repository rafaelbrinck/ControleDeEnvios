using ControleEnvios.Dtos;
using ControleEnvios.Modals;
using ControleEnvios.Repository;

namespace ControleEnvios.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _repository;
        
        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ClienteReadDto>> GetAll()
        {
            var clientes = await _repository.GetAll();
            var clientesDto = clientes.Select(c => new ClienteReadDto(c)).ToList();
            return clientesDto;
        }

        public async Task<ClienteReadDto?> GetById(int id)
        {
            var cliente = await _repository.GetById(id);
            var clienteDto = new ClienteReadDto(cliente!);
            return clienteDto;
        }
        public void Delete(int id)
        {
            _repository.Delete(id);
        }
        public async Task<ClienteReadDto> Update(Cliente cliente)
        {
            var clienteExcluido = new ClienteReadDto(await _repository.Update(cliente));
            return clienteExcluido;
        }
        public async Task<ClienteReadDto> Insert(ClienteCreateDto cliente)
        {
            Cliente novoCliente = new Cliente
            {
                Nome = cliente.Nome,
                Cep = cliente.Cep,
                Numero = cliente.Numero,
                Complemento = cliente.Complemento,
                Telefone = cliente.Telefone,
            };
            var clienteInserido = await _repository.Insert(novoCliente);

            var clienteReadDto = new ClienteReadDto(clienteInserido);

            return clienteReadDto;
        }
    }
}
