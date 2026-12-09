using System.Text.Json.Serialization;

namespace TiendaConMongoDB.Comun
{
    public class RespuestaError
    {

        [JsonPropertyName("codigo")]
        public int Codigo { get; set; }

        [JsonPropertyName("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        public RespuestaError(int codigo, string descripcion)
        {
            this.Codigo = codigo;
            this.Descripcion = descripcion;
        }
    }
}
