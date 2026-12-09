using Microsoft.AspNetCore.Mvc;
using TiendaConMongoDB.Comun;
using TiendaConMongoDB.Models;
using TiendaConMongoDB.Repositories;

namespace TiendaConMongoDB.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductosController : ControllerBase
{
    private readonly ProductosRepository _productoRepository;
    public ProductosController(ProductosRepository productoRepository)
    {
        _productoRepository = productoRepository;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Producto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status500InternalServerError)]
    public ActionResult<List<Producto>> ObtenerTodos()
    {
        try
        {
            var productos = _productoRepository.ObtenerTodos();
            return Ok(productos);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new RespuestaError(500, $"Error al obtener los productos: {ex.Message}"));
        }
    }

    [HttpGet("{id:length(24)}")]
    [ProducesResponseType(typeof(Producto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status500InternalServerError)]
    public ActionResult<Producto> ObtenerProductoPorId(string id)
    {
        try
        {
            var producto = _productoRepository.ProductoPorId(id);

            if (producto is null)
                return NotFound(new RespuestaError(404, $"No se encontró el producto con Id '{id}'."));

            return Ok(producto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new RespuestaError(500, $"Error al buscar el producto: {ex.Message}"));
        }
    }

    [HttpGet("nombre/{nombre}")]
    [ProducesResponseType(typeof(Producto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status500InternalServerError)]
    public ActionResult<Producto> ObtenerProductoPorNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            return BadRequest(new RespuestaError(400, "El nombre del producto no puede estar vacío."));
        }

        var producto = _productoRepository.ProductoPorNombre(nombre);

        if (producto == null)
        {
            return NotFound($"No se encontró ningún producto con el nombre '{nombre}'.");
        }

        return Ok(producto);
    }
    [HttpPost]
    [ProducesResponseType(typeof(Producto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status500InternalServerError)]
    public ActionResult<Producto> Crear([FromBody] Producto nuevoProducto)
    {
        ResultadoOperacion resultado = _productoRepository.Crear(nuevoProducto);

        if (!resultado.Exito)
        {
            switch (resultado.Error)
            {
                case TipoError.Duplicado:
                    return Conflict(new RespuestaError(409, resultado.Mensaje));
                default:
                    return StatusCode(StatusCodes.Status500InternalServerError, new RespuestaError(500, resultado.Mensaje));
            }
        }

        return CreatedAtAction(nameof(ObtenerProductoPorId), new { id = nuevoProducto.Id }, nuevoProducto);
    }
}