using Emprestimos.Application.Interfaces;
using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Services
{
    public class ClienteService
    {
        private readonly IClienteDAO _clienteDao;

        public ClienteService(IClienteDAO clienteDao)
        {
            _clienteDao = clienteDao;
        }

        public int CodigoCliente => _clienteDao.CodigoCliente;

        public bool cadastrarCliente(ClienteDTO cliente) => _clienteDao.cadastrarCliente(cliente);

        public bool EditarCliente(ClienteDTO cliente) => _clienteDao.EditarCliente(cliente);

        public bool CpfJaCadastrado(string cpf) => _clienteDao.CpfJaCadastrado(cpf);

        public bool CpfDeClienteCadastrado(int codigoCliente, string cpf) => _clienteDao.CpfDeClienteCadastrado(codigoCliente, cpf);

        public DataTable ListarClientes(ClienteDTO cliente) => _clienteDao.ListarClientes(cliente);

        public ClienteDTO BuscarClientePorCodigo(int codigoCliente) => _clienteDao.BuscarClientePorCodigo(codigoCliente);

        public ClienteDTO BuscarClientePorNome(string nomeCliente) => _clienteDao.BuscarClientePorNome(nomeCliente);
    }
}
