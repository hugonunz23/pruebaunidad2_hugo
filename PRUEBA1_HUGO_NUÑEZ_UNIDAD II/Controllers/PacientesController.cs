using Microsoft.AspNetCore.Mvc;
using PRUEBA_UNI2_HUGO_NUÑEZ.Features.Pacientes;
using PRUEBA1_HUGO_NUÑEZ_UNIDAD_II.Entities;
namespace PRUEBA1_HUGO_NUÑEZ_UNIDAD_II.Controllers
{
    [Route("api/PacientesController")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly PacientesAppService pacientesAppService;

        public PacientesController(PacientesAppService pacientesAppService)
        {
            this.pacientesAppService = pacientesAppService;
        }

        [HttpGet("ListarPacientes")]
        public IActionResult ObtenerPacientes()
        {
            return Ok(pacientesAppService.ObtenerPacientes());
        }

        [HttpGet("ObtenerPacientePorId/{id}")]
        public IActionResult ObtenerPacientePorId([FromRoute] int id)
        {
            return Ok(pacientesAppService.ObtenerPacientePorId(id));
        }

        [HttpPost("AgregarPaciente")]
        public IActionResult AgregarPaciente([FromBody] Paciente paciente)
        {
            pacientesAppService.AgregarPaciente(paciente);
            return Ok("Paciente agregado exitosamente.");
        }

        [HttpPut("ActualizarPaciente")]
        public IActionResult ActualizarPaciente([FromBody] Paciente paciente)
        {
            pacientesAppService.ActualizarPaciente(paciente);
            return Ok("Paciente actualizado exitosamente.");
        }

        [HttpDelete("EliminarPaciente/{id}")]
        public IActionResult EliminarPaciente([FromRoute] int id)
        {
            pacientesAppService.EliminarPaciente(id);
            return Ok("Paciente eliminado exitosamente.");
        }

    }
}
