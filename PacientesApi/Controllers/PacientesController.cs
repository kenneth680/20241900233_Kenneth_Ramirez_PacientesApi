using Microsoft.AspNetCore.Mvc;
using PacientesApi.AppServices;
using PacientesApi.Modelos;

namespace PacientesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly PacienteAppService _appService;

        public PacientesController(PacienteAppService appService)
        {
            _appService = appService;
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            var lista = _appService.ObtenerTodos();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var paciente = _appService.ObtenerPorId(id);
            if (paciente == null)
                return NotFound($"No se encontro el paciente con ID {id}.");

            return Ok(paciente);
        }

        [HttpPost]
        public IActionResult Agregar([FromBody] Paciente paciente)
        {
            var (exito, mensaje) = _appService.Agregar(paciente);
            if (!exito) return BadRequest(mensaje);

            return Ok(mensaje);
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] Paciente paciente)
        {
            var (exito, mensaje) = _appService.Actualizar(id, paciente);
            if (!exito) return BadRequest(mensaje);

            return Ok(mensaje);
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var (exito, mensaje) = _appService.Eliminar(id);
            if (!exito) return NotFound(mensaje);

            return Ok(mensaje);
        }
    }
}