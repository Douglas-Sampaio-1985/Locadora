using Locadora.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Locadora.Repositorio
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly LocadoraDbContext _context;
        public UsuarioRepositorio(LocadoraDbContext context)
        {
            _context = context;
        }

        public void Salvar(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }
        public void Atualizar(Usuario usuario)
        {
            var usuarioExistente = _context.Usuarios.Find(usuario.Id);
            if (usuarioExistente != null)
            {
                usuarioExistente.Nome = usuario.Nome;
                usuarioExistente.Sobrenome = usuario.Sobrenome;
                usuarioExistente.Cpf = usuario.Cpf;
                usuarioExistente.Cnh = usuario.Cnh;
                usuarioExistente.Email = usuario.Email;
                usuarioExistente.Senha = usuario.Senha;
                _context.SaveChanges();
            }

        }

        public Usuario ObterPorId(int id)
        {
            return _context.Usuarios.Find(id);
        }

        public List<Usuario> ObterTodos()
        {
            return _context.Usuarios.ToList();
        }

        public void Remover(int id)
        {
            var usuarioParaRemover = ObterPorId(id);
            if (usuarioParaRemover != null)
            {
                _context.Usuarios.Remove(usuarioParaRemover);
                _context.SaveChanges();
            }
        }

    }
}
