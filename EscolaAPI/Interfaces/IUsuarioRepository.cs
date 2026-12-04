using EscolaAPI.Models;
namespace EscolaAPI.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario ? BuscarPorEmailSenha(string email, string senha);
    }
}
