using CCL.Infraestructure.DB.Context;
using CCL.Infraestructure.DB.Entities.Producto;

namespace CCL.Infraestructure.Repositorio.Producto
{
    public class ProductoRepository
    {
        private readonly CCLContext _context;
        public ProductoRepository(CCLContext context)
        {
            _context = context;
        }

        public ProductoEntity Actualizar(ProductoEntity ProductoEntity)
        {
            _context.Producto.Update(ProductoEntity);
            _context.SaveChanges();
            return ProductoEntity;
        }

        public ProductoEntity Crear(ProductoEntity ProductoEntity)
        {
            _context.Producto.Add(ProductoEntity);
            _context.SaveChanges();
            return ProductoEntity;
        }

        public void Eliminar(ProductoEntity ProductoEntity)
        {
            _context.Producto.Remove(ProductoEntity);
            _context.SaveChanges();
        }

        public List<ProductoEntity> ObtenerProductos()
        {
            return _context.Producto.ToList();
        }

        public ProductoEntity? ObtenerProductos(long id)
        {
            return _context.Producto.Find(id);
        }
    }
}
