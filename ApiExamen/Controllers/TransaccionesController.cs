using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiExamen.Modelos;

namespace ApiExamen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransaccionesController : ControllerBase
    {
        public readonly BcpExamenContext _dbContext;

        public TransaccionesController(BcpExamenContext _Context)
        {
            _dbContext = _Context;
        }

        [HttpGet("ListaMoneda")]
        public IActionResult comboxMoneda()
        {
            List<Moneda> combox=new List<Moneda>();
            try
            {
                combox = _dbContext.Moneda.ToList();
                return Ok(combox);
            }
            catch (Exception ex)
            {
                return BadRequest(new[] { new { institucion = "Error de consulta: " + ex.Message } });
            }
        }
    }
}
