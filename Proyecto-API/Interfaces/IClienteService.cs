using Proyecto_API.DTOs;

namespace Proyecto_API.Interfaces
{
    public interface IClienteService
    {
        Task<IEnumerable<ClienteDto>> ListarClientes();

        Task<ClienteDto> ConsultarCliente(int id);

        Task<bool> AgregarCliente(ClienteDto cliente);

        Task<bool> ActualizarCliente(ClienteDto cliente);

        Task<bool> EliminarCliente(int id);
    }
}
