using Locadora.Dominio;
using Locadora.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Locadora.Servico
{
    public class UsuarioServico : IUsuarioServico
    {
        private readonly IUsuarioRepositorio _repositorio;
        public UsuarioServico(IUsuarioRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        public void AdicionarUsuario(string nome, string sobrenome, string cpf, string cnh, string email, string senha)
        {
            var usuario = new Usuario(nome, sobrenome, cpf, cnh, email, senha);
            _repositorio.Salvar(usuario);
        }

        public void AtualizarUsuario(Usuario usuario)
        {
            _repositorio.Atualizar(usuario);
        }

        public Usuario ObterPorId(int id)
        {
            return _repositorio.ObterPorId(id);
        }

        public List<Usuario> ObterTodos()
        {
            return _repositorio.ObterTodos();
        }

        public void RemoverUsuario(int id)
        {
            _repositorio.Remover(id);
        }
    }
}
