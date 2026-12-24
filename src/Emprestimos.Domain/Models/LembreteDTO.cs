using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emprestimos.Domain.Models
{
    /// <summary>
    /// Representa um lembrete (DTO) contendo os dados de um lembrete.
    /// </summary>
    public class LembreteDTO
    {
        public int Codigo { get; set; }
        public int CodigoFuncionario { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Situacao { get; set; }
    }
}
