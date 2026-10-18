using DTO.categorias;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces
{
    public interface ICategoria
    {
        Task InsertarCategoria(CrearCategoriaDTO crearCDTO);
        Task<IEnumerable<ConsultarCategoriaDTO>> ConsultarCategoria();
        Task ActualizarCategoria(ActualizarCategoriaDTO actualizarCDTO);
        Task EliminarCategoria(EliminarCategoriaDTO eliminarCDTO);
    }
}
