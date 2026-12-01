using EscolaAPI.Contexts;
using EscolaAPI.Interfaces;
using EscolaAPI.Models;

namespace EscolaAPI.Repositories
{
    public class CursoRepository : ICursoRepsitory

    {
        //Responsavel com a conexao com o banco de dados

        //Campo

        //Injetar o contexto da escola no repositorio - uma cozinha precisa de fogo (EscolaContext) para preparar a comida (CursoRepository)
        //Para fazer os pratos; Em vez de criar a classe Context sozinha,
        //ela pede no construtor da API para entregar pronta
        //Isso se chama injeção de dependencia - o contexto ja vem pronto para ser usado.
        private readonly EscolaContext _context;
        //Injeacao de dependencia - construtor - >  A API ENTREGA O EscolaContext ja pronto para ser usado;

        public CursoRepository(EscolaContext context)  
        {
            _context = context;
        }
        //INSERT INTO CURSO
        public void Cadastrar(Curso curso)
        {
            if (curso == null)
            {
                throw new ArgumentNullException(nameof(curso));
            }

            if (curso.CargaHoraria < 1 || curso.CargaHoraria > 1000)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(curso.CargaHoraria),
                    "A carga horária deve estar entre 1 e 1000 horas.");
            }

            _context.Curso.Add(curso);
            _context.SaveChanges();
        }

        public List<Curso> ListarTodos()
        {
            return _context.Curso.ToList();
        }
  
        

        public Curso? BuscarPorId(int id)
        {   
            return _context.Curso.Find(id);
        }
        public void Deletar(int id)
        {
            var curso = _context.Curso.Find(id);
            if (curso != null)
            {
                _context.Curso.Remove(curso);
                _context.SaveChanges();
            }
        }

        public void Atualizar(int id, Curso curso)
        {
            if (curso == null)
            {
                throw new ArgumentNullException(nameof(curso));
            }

            if (curso.CargaHoraria < 1 || curso.CargaHoraria > 1000)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(curso.CargaHoraria),
                    "A carga horária deve estar entre 1 e 1000 horas.");
            }

            var cursoExistente = _context.Curso.Find(id);

            if (cursoExistente == null)
            {
                throw new KeyNotFoundException("Curso não encontrado.");
            }

            cursoExistente.Nome = curso.Nome;
            cursoExistente.CargaHoraria = curso.CargaHoraria;
            cursoExistente.RegistroProfessor = curso.RegistroProfessor;

            _context.SaveChanges();
        }
    }

        
}
