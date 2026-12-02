using _4VGymAPI.Models;
using GrsEF.Dtos;
using GrsEF.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GrsEF.Controllers
{
    [ApiController]
    [Route("api/albergues")]
    public class AlberguesController : ControllerBase
    {
        private readonly AlberguesRepository _alberguesRepository;
        public AlberguesController(AlberguesRepository alberguesRepository)
        {
            _alberguesRepository = alberguesRepository;
        }

        [HttpDelete("{idAlbergue}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
        public ActionResult BorrarAlbergue(string idAlbergue, [FromQuery] bool? forzarBorrado)
        {
            if (string.IsNullOrWhiteSpace(idAlbergue))
            {
                return BadRequest(new RespuestaError(400, "El id del albergue no puede estar vacío."));
            }
            BorrarAlbergueDTO baD = new()
            {
                IdAlbergue = idAlbergue,
                ForzarBorrado = forzarBorrado.GetValueOrDefault(),
            };

            (int codigo, string mensaje) = _alberguesRepository.Delete(baD);

            if (codigo == 404 || codigo == 409)
            {
                if (codigo == 409) 
                {
                    return Conflict(new RespuestaError(codigo, mensaje));
                }

                return NotFound(new RespuestaError(codigo, mensaje));
            }

            return StatusCode(codigo, new
            {
                resultado = mensaje,
            });
        }
    }
}
