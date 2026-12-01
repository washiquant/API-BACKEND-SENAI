using EscolaAPI.Interfaces;
using EscolaAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EscolaAPI.Repositories;
namespace EscolaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursoController : ControllerBase
    {


        private readonly ICursoRepsitory _cursoRepository;

        public CursoController(ICursoRepsitory cursoRepsitory)
        {
            _cursoRepository = cursoRepsitory;
        }

        //GET: api/Curso
        [HttpGet]
        public IActionResult ListarTodos()

        {
            return Ok(_cursoRepository.ListarTodos());

        }
        [HttpPost]
        public IActionResult Cadastrar(Curso curso)
        {
            _cursoRepository.Cadastrar(curso);
            return StatusCode(201);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] Curso curso)
        {
            if (curso == null)
            {
                return BadRequest("O corpo da requisição é obrigatório.");
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (_cursoRepository.BuscarPorId(id) == null)
            {
                return NotFound();
            }
            _cursoRepository.Atualizar(id, curso);
            return NoContent();//204 - No Content

        }
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            if (_cursoRepository.BuscarPorId(id) == null)
            {
                return NotFound();
            }
            _cursoRepository.Deletar(id);
            return NoContent();//204 - No Content

        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var curso = _cursoRepository.BuscarPorId(id);
            if (curso == null)
            {
                return NotFound();
            }
            return Ok(curso);
        }
    }
}
