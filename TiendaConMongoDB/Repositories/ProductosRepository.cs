using MongoDB.Driver;
using TiendaConMongoDB.Comun;
using TiendaConMongoDB.Models;
namespace TiendaConMongoDB.Repositories;

public class ProductosRepository
{
    // IMongoCollection representa el tipo colección y IMongoDatabase la base de datos en MongoDB.
    private readonly IMongoCollection<Producto> _productos;
    public ProductosRepository(IMongoDatabase baseDatos) // Recibe la instancia de la base de datos inyectada desde Program.cs.
    {
        _productos = baseDatos.GetCollection<Producto>("productos"); // Selecciona la colección "productos" de la base de datos y la mapea al modelo Producto.
    }

    public Producto? ProductoPorId(string id)
    {
        return _productos.Find(p => p.Id == id).FirstOrDefault();// Busca el primer documento cuyo Id coincida con el parámetro recibido (null si no existe)
    }

    public Producto? ProductoPorNombre(string nombre) // Devuelve el único producto posible que tenga ese nombre
    {
        if (string.IsNullOrWhiteSpace(nombre)) return null;
        Producto? producto = _productos.Find(p => p.Nombre.ToLower() == nombre.ToLower()).SingleOrDefault();
        return producto;
    }

    public List<Producto> ObtenerTodos()
    {
        return _productos.Find(p => true).ToList();// Busca todos los documentos de la colección y los convierte en una lista en memoria. 
    }

    public ResultadoOperacion Crear(Producto nuevoProducto) // Devuelve mensaje si se ha producido un error
    {
        if (ProductoPorNombre(nuevoProducto.Nombre) != null)
            return new ResultadoOperacion(TipoError.Duplicado, $"Ya existe un producto con el nombre '{nuevoProducto.Nombre}'");
        try
        {
            _productos.InsertOne(nuevoProducto);// Inserta un nuevo documento en la colección (MongoDB le asigna el ObjectId automáticamente).
        }
        catch (Exception exc)
        {
            return new ResultadoOperacion(TipoError.ErrorInterno, exc.Message);

        }
        return new ResultadoOperacion();
    }

}
