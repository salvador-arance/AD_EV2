namespace TiendaConMongoDB.Models
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;

    public class Producto
    {
        [BsonId] // Indica a MongoDB que esta propiedad actúa como la clave primaria única (_id) del documento.
        [BsonRepresentation(BsonType.ObjectId)] // Convierte automáticamente el tipo ObjectId nativo de MongoDB a un string de 24 caracteres en C# (y viceversa).
        public string? Id { get; set; } // Identificador único del producto; admite null porque al crearlo todavía no tiene Id asignado.
        [BsonElement("nombre")] // Mapea esta propiedad con el campo exacto "nombre" (en minúsculas) dentro del documento BSON de MongoDB.
        public string Nombre { get; set; } = string.Empty;
        [BsonElement("categoria")]
        public string Categoria { get; set; } = string.Empty;
        [BsonElement("precio")]
        public decimal Precio { get; set; }
        [BsonElement("stock")]
        public int Stock { get; set; }
        [BsonElement("etiquetas")]
        public List<string> Etiquetas { get; set; } = new();
    }
}
