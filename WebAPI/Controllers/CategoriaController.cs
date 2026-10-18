using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DTO.categorias;
using Interfaces;
using Services;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ServicesCategoria servicesCategoria;

        //Constructor
        public CategoriaController(ServicesCategoria servicesCategoria)
        {
            this.servicesCategoria = servicesCategoria;
        }

        //Consultar categorias
        [HttpGet("ConsultarCategoria")]
        public async Task<IActionResult> ConsultarCategorias()
        {
            var listacategorias = await servicesCategoria.ConsultarCategoria();
            return Ok(listacategorias);
        }

        //Registrar categoria
        [HttpPost("InsertarCategoria")]
        public async Task<IActionResult> InsertarCategoria([FromBody] CrearCategoriaDTO crearCDTO)
        {
            var response = await servicesCategoria.InsertarCategoria(crearCDTO);
            return Ok(response);
        }

        //Actualizar categoria
        [HttpPut("ActualizarCategoria")]
        public async Task<IActionResult> ActualizarCategoria([FromBody] ActualizarCategoriaDTO actualizarCDTO)
        {
            var response = await servicesCategoria.ActualizarCategoria(actualizarCDTO);
            return Ok(response);
        }

        //Eliminar categoria
        [HttpDelete("EliminarCategoria")]
        public async Task<IActionResult> EliminarCategoria([FromBody] EliminarCategoriaDTO eliminarCDTO)
        {
            var response = await servicesCategoria.EliminarCategoria(eliminarCDTO);
            return Ok(response);
        }
    }
}

