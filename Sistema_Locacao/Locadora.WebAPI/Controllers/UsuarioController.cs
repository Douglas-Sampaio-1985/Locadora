using Locadora.Servico;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Locadora.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioServico _usuarioServico;
        public UsuarioController(IUsuarioServico usuarioServico)
        {
            _usuarioServico = usuarioServico;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var usuarios = _usuarioServico.ObterTodos();
            return Ok(usuarios);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var usuario = _usuarioServico.ObterPorId(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return Ok(usuario);
        }
        [HttpPost]
        public IActionResult Post([FromBody] Dominio.Usuario usuario)
        {
            _usuarioServico.AdicionarUsuario(usuario.Nome, usuario.Sobrenome, usuario.Cpf, usuario.Cnh, usuario.Email, usuario.Senha);
            return CreatedAtAction(nameof(Get), new { id = usuario.Id }, usuario);
        }
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Dominio.Usuario usuario)
        {
            var usuarioExistente = _usuarioServico.ObterPorId(id);
            if (usuarioExistente == null)
            {
                return NotFound();
            }
            usuario.Id = id;
            _usuarioServico.AtualizarUsuario(usuario);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var usuarioExistente = _usuarioServico.ObterPorId(id);
            if (usuarioExistente == null)
            {
                return NotFound();
            }
            _usuarioServico.RemoverUsuario(id);
            return NoContent();
        }
    }
}
