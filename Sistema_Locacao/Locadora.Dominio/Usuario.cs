using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Locadora.Dominio
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string? Sobrenome { get; set; }
        public string Cpf { get; set; }
        public string Cnh { get; set; }
        public string Email { get; set; }

        public string Senha { get; set; }

        public Usuario(string nome, string sobrenome, string cpf, string cnh, string email, string senha)
        {
            Nome = nome;
            Sobrenome = sobrenome;
            Cpf = cpf;
            Cnh = cnh;
            Email = email;
            Senha = senha;
        }
    }
}
