using EscolaAPI.Contexts;
using EscolaAPI.Interfaces;
using EscolaAPI.Models;

namespace EscolaAPI.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly EscolaContext _context;
        //Injeacao de dependencia - construtor - >  A API ENTREGA O EscolaContext ja pronto para ser usado;

        public UsuarioRepository(EscolaContext context)
        {
            _context = context;
        }

        public Usuario? BuscarPorEmailSenha(string email, string senha)
        {
            return _context.Usuario.FirstOrDefault(u => u.Email == email && u.Senha == senha);
        }
    }
}
