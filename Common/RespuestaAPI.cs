using System;
using System.Collections.Generic;
using System.Text;

namespace Common
{
    public class RespuestaAPI<T>
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public T Resultado { get; set; }

        public RespuestaAPI() { }

        public RespuestaAPI(bool exito, string mensaje, T resultado)
        {
            Exito = exito;
            Mensaje = mensaje;
            Resultado = resultado;  
        }

        public static RespuestaAPI<T> CrearExito(T resultado, string mensaje = "Operación realizada con éxito")
        {
            return new RespuestaAPI<T>(true, mensaje, resultado);
        }

        public static RespuestaAPI<T> CrearError(string mensaje)
        {
            return new RespuestaAPI<T>(false, mensaje, default(T));
        }
    }
}