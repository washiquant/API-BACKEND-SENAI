using EscolaAPI.Contexts;
using EscolaAPI.Interfaces;
using EscolaAPI.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EscolaAPI.Models;
using System.Text;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

using Microsoft.IdentityModel.JsonWebTokens;

namespace EscolaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LoginController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;

        private readonly IConfiguration _configuration;
        //Injeacao de dependencia - construtor - >  A API ENTREGA O EscolaContext ja pronto para ser usado;

        public LoginController(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }
        [HttpPost]
        public IActionResult LoginUsuario(Login login)
        {
            //validar se o usuario existe.

            Usuario? usuario = _usuarioRepository.BuscarPorEmailSenha(login.Email, login.Senha);

            if(usuario == null)
            {
                return Unauthorized("E-mail ou senha inválidos.");
            }
            //se existir vamos criar as regras do TOKEN

            //retornar o TOKEN para o usuario



            var claims = new List<Claim>
            {
                new Claim ("id", usuario.IdUsuario.ToString()), //gerado pelo NEWID()
                new Claim ("tipo", usuario.Perfil)

            };
            //vamos assinar com a chave secreta
            var chave = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Chave"]));


            //criar o cracha - regras. valida e assinatura
            var cracha = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(6),
                SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256Signature) // Assinatura do Cracha
            };

            string token = new JsonWebTokenHandler().CreateToken(cracha);

            //retorna o TOKEN para o usuario

            return Ok(login);

        }
    }
}
