namespace TiendaConMongoDB.Comun
{
    public enum TipoError // Nos permitirá enumerar diferentes tipos de error
    {
        Ninguno,
        NoEncontrado,
        Duplicado,
        SinCambios,
        ErrorInterno
    }

    public class ResultadoOperacion
    {
        public bool Exito
        {
            get
            {
                return Error == TipoError.Ninguno;
            }
        }

        public TipoError Error { get; set; } = TipoError.Ninguno;
        public string Mensaje { get; set; } = string.Empty;

        // Constructor por defecto para cuando la operación ha ido bien (Exito = true)
        public ResultadoOperacion()
        {
            Error = TipoError.Ninguno;
            Mensaje = string.Empty;
        }

        // Constructor con parámetros para cuando se produce un error
        public ResultadoOperacion(TipoError error, string mensaje)
        {
            Error = error;
            Mensaje = mensaje;
        }
    }
}
