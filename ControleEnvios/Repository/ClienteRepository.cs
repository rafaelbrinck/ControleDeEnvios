using ControleEnvios.Dtos;
using ControleEnvios.Modals;

namespace ControleEnvios.Repository
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly Supabase.Client _client;

        public ClienteRepository(Supabase.Client client)
        {
            _client = client;
        }

        public async Task<List<Cliente>> GetAll()
        {
            return (await _client.From<Cliente>().Get()).Models;
        }

        public async Task<Cliente?> GetById(int id)
        {
            return (await _client.From<Cliente>().Filter("id", Supabase.Postgrest.Constants.Operator.Equals, id).Get()).Models.FirstOrDefault();
        }
        public async void Delete(int id)
        {
            await _client.From<Cliente>().Where(cli => cli.Id == id).Delete();
        }
        public async Task<Cliente> Update(Cliente cliente)
        {
            var response = await _client.From<Cliente>().Update(cliente);
            return response.Models.First();
        }
        public async Task<Cliente> Insert(Cliente cliente)
        {
            var response = await _client.From<Cliente>().Insert(cliente);
            return response.Models.First();
        }
    }
}
