using Common;
using DTO.categorias;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;


namespace Services
{
    public class ServicesCategoria
    {
        private readonly ICategoria _categoriaService;

        public ServicesCategoria(ICategoria categoriaService)
        {
            _categoriaService = categoriaService;
        }

        //Insertar Categoria 
        public async Task<RespuestaAPI<string>> InsertarCategoria(CrearCategoriaDTO crearCDTO)
        {
            try
            {
                var Catego = new CrearCategoriaDTO
                {
                    nombre = crearCDTO.nombre,
                    descripcion = crearCDTO.descripcion,
                    color_hex = crearCDTO.color_hex,
                    orden = crearCDTO.orden
                };
                await _categoriaService.InsertarCategoria(Catego);
                return RespuestaAPI<string>.CrearExito("Categoria insertada correctamente");
            }
            catch (SqlException ex)
            {
                return RespuestaAPI<string>.CrearError($"Error de SQL: {ex.Message}");
            }
            catch (Exception ex)
            {
                return RespuestaAPI<string>.CrearError($"Error: {ex.Message}");
            }

        }


        //Consultar Categoria
        public async Task<RespuestaAPI<IEnumerable<ConsultarCategoriaDTO>>> ConsultarCategoria()
        {
            var ListaCategorias = await _categoriaService.ConsultarCategoria();
            var resultado = ListaCategorias.Select(r => new ConsultarCategoriaDTO
            {
                categoria_id = r.categoria_id,
                nombre = r.nombre,
                descripcion = r.descripcion,
                color_hex = r.color_hex,
                orden = r.orden
            });
            return RespuestaAPI<IEnumerable<ConsultarCategoriaDTO>>.CrearExito(resultado, "Consulta de categorias exitosa");
        }

        //Actualizar Categoria
        public async Task<RespuestaAPI<string>> ActualizarCategoria(ActualizarCategoriaDTO actualizarCDTO)
        {
            try
            {
                var Catego = new ActualizarCategoriaDTO
                {
                    categoria_id = actualizarCDTO.categoria_id,
                    nombre = actualizarCDTO.nombre,
                    descripcion = actualizarCDTO.descripcion,
                    color_hex = actualizarCDTO.color_hex,
                    orden = actualizarCDTO.orden
                };
                await _categoriaService.ActualizarCategoria(Catego);
                return RespuestaAPI<string>.CrearExito("Categoria actualizada correctamente");
            }
            catch (SqlException ex)
            {
                return RespuestaAPI<string>.CrearError($"Error de SQL: {ex.Message}");
            }
            catch (Exception ex)
            {
                return RespuestaAPI<string>.CrearError($"Error: {ex.Message}");
            }
        }

        //Eliminar Categoria
        public async Task<RespuestaAPI<string>> EliminarCategoria(EliminarCategoriaDTO eliminarCDTO)
        {

            try
            {
                await _categoriaService.EliminarCategoria(eliminarCDTO);
                return RespuestaAPI<string>.CrearExito("Categoria eliminada correctamente");
            }
            catch (SqlException ex)
            {
                return RespuestaAPI<string>.CrearError($"Error de SQL: {ex.Message}");
            }
            catch (Exception ex)
            {
                return RespuestaAPI<string>.CrearError($"Error: {ex.Message}");
            }
        }
    }
}
