using ControleEnvios.Dtos;
using ControleEnvios.Modals;
using ControleEnvios.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ControleEnvios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController
    {
        private readonly ClienteService _service;
        public ClienteController(ClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClienteReadDto>>> GetAll()
        {
            try
            {
                var clientes = await _service.GetAll();
                return clientes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClienteReadDto?>> GetById(int id)
        {
            try
            {
                var cliente = await _service.GetById(id);
                return cliente;

            } catch (Exception ex) {
                throw new Exception(ex.Message, ex);
            }

        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            try
            {
                _service.Delete(id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        [HttpPut]
        public async Task<ActionResult<ClienteReadDto>> Update(Cliente cliente)
        {
            try
            {
                var clienteAlterado = await _service.Update(cliente);
                return clienteAlterado;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

        }

        [HttpPost]
        public async Task<ActionResult<ClienteReadDto>> Insert(ClienteCreateDto cliente)
        {
            try
            {
                var novoCliente = await _service.Insert(cliente);
                return novoCliente;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
    }
}
