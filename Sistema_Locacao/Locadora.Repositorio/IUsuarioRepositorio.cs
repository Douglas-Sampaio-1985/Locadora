using Locadora.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Locadora.Repositorio
{
    public interface IUsuarioRepositorio
    {
        void Salvar(Usuario usuario);
        List<Usuario> ObterTodos();
        Usuario ObterPorId(int id);
        void Atualizar(Usuario usuario);
        void Remover(int id);
    }
}
