using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IClienteDAO
    {
        int CodigoCliente { get; }

        bool cadastrarCliente(ClienteDTO cliente);
        bool EditarCliente(ClienteDTO cliente);
        bool CpfJaCadastrado(string cpf);
        bool CpfDeClienteCadastrado(int codigoCliente, string cpf);
        DataTable ListarClientes(ClienteDTO cliente);
        ClienteDTO BuscarClientePorCodigo(int codigoCliente);
        ClienteDTO BuscarClientePorNome(string nomeCliente);
    }
}
