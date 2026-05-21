using Microsoft.AspNetCore.Mvc;
using ApiRecompensas.Models;

namespace ApiRecompensas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecompensasController : ControllerBase
    {
        private static List<Recompensa> recompensas = new List<Recompensa>()
        {
            new Recompensa
            {
                Id = 1,
                Nombre = "Tarjeta Amazon",
                Descripcion = "Gift card",
                CostoPuntos = 100,
                Stock = 5
            }
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(recompensas);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var recompensa = recompensas.FirstOrDefault(x => x.Id == id);

            if (recompensa == null)
                return NotFound();

            return Ok(recompensa);
        }

        [HttpPost]
        public IActionResult Post(Recompensa recompensa)
        {
            recompensas.Add(recompensa);
            return Ok(recompensa);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Recompensa recompensaActualizada)
        {
            var recompensa = recompensas.FirstOrDefault(x => x.Id == id);

            if (recompensa == null)
                return NotFound();

            recompensa.Nombre = recompensaActualizada.Nombre;
            recompensa.Descripcion = recompensaActualizada.Descripcion;
            recompensa.CostoPuntos = recompensaActualizada.CostoPuntos;
            recompensa.Stock = recompensaActualizada.Stock;

            return Ok(recompensa);
        }

        [HttpPatch("{id}/stock")]
        public IActionResult PatchStock(int id, [FromBody] int stock)
        {
            var recompensa = recompensas.FirstOrDefault(x => x.Id == id);

            if (recompensa == null)
                return NotFound();

            recompensa.Stock = stock;

            return Ok(recompensa);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var recompensa = recompensas.FirstOrDefault(x => x.Id == id);

            if (recompensa == null)
                return NotFound();

            recompensas.Remove(recompensa);

            return Ok();
        }
    }
}