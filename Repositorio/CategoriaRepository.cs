using DTO.categorias;
using Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Repositorio
{
    public class CategoriaRepository : ICategoria
    {
        private readonly string _connectionString;

        public CategoriaRepository(string Conexion)
        {
            _connectionString = Conexion;
        }

        public async Task ActualizarCategoria(ActualizarCategoriaDTO actualizarCDTO)
        {
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_ActualizarCategoria", cn); //se manda a llamar al procedimiento almacenado
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@categoria_id", actualizarCDTO.categoria_id);
            cmd.Parameters.AddWithValue("@nombre", actualizarCDTO.nombre);
            cmd.Parameters.AddWithValue("@descripcion", actualizarCDTO.descripcion);
            cmd.Parameters.AddWithValue("@color_hex", actualizarCDTO.color_hex);
            cmd.Parameters.AddWithValue("@orden", actualizarCDTO.orden);
            await cn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<ConsultarCategoriaDTO>> ConsultarCategoria()
        {
            var categoriasLista = new List<ConsultarCategoriaDTO>();
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_ObtenerCategorias", cn); //se manda a llamar al procedimiento almacenado
            cmd.CommandType = CommandType.StoredProcedure;
            await cn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var categoria = new ConsultarCategoriaDTO
                {
                    categoria_id = reader.GetInt32(reader.GetOrdinal("categoria_id")),
                    nombre = reader.GetString(reader.GetOrdinal("nombre")),
                    descripcion = reader.GetString(reader.GetOrdinal("descripcion")),
                    porcentaje_completado = reader.GetInt32(reader.GetOrdinal("porcentaje_completado")),
                    color_hex = reader.GetString(reader.GetOrdinal("color_hex")),
                    orden = reader.GetInt32(reader.GetOrdinal("orden"))
                };
                categoriasLista.Add(categoria);
            }
            return categoriasLista;
        }

        public async Task EliminarCategoria(EliminarCategoriaDTO eliminarCDTO)
        {
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_EliminarCategoria", cn); //se manda a llamar al procedimiento almacenado
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@categoria_id", eliminarCDTO.categoria_id);
            await cn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task InsertarCategoria(CrearCategoriaDTO crearCDTO)
        {
            using var cn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_CrearCategoria", cn); //se manda a llamar al procedimiento almacenado
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@nombre", crearCDTO.nombre);
            cmd.Parameters.AddWithValue("@descripcion", crearCDTO.descripcion);
            cmd.Parameters.AddWithValue("@color_hex", crearCDTO.color_hex);
            cmd.Parameters.AddWithValue("@orden", crearCDTO.orden);
            await cn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
