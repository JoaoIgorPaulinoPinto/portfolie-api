using Microsoft.AspNetCore.Mvc;
using MinhaApi.Models;
using MinhaApi.Repositories;

namespace porfolie.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioRepository _repo;

        public UsuarioController(UsuarioRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_repo.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var prod = _repo.GetById(id);
            if (prod == null) return NotFound();
            return Ok(prod);
        }

        [HttpPost]
        public IActionResult Create(Produto produto)
        {
            _repo.Add(produto);
            return Created("", produto);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Produto produto)
        {
            produto.Id = id;
            _repo.Update(produto);
            return Ok(produto);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            return Ok();
        }
    }
}
