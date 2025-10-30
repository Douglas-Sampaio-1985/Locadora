using Locadora.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Locadora.Servico
{
    public interface IUsuarioServico
    {
        void AdicionarUsuario(string nome, string sobrenome, string cpf, string cnh, string email, string senha);
        List<Usuario> ObterTodos();
        Usuario ObterPorId(int id);
        void AtualizarUsuario(Usuario usuario);
        void RemoverUsuario(int id);
    }
}
