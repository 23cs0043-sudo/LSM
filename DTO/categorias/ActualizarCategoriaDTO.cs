using System;
using System.Collections.Generic;
using System.Text;

namespace DTO.categorias
{
    public class ActualizarCategoriaDTO
    {
        public int categoria_id { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public int porcentaje_completado { get; set; }
        public string color_hex { get; set; }
        public int orden { get; set; }
    }
}
