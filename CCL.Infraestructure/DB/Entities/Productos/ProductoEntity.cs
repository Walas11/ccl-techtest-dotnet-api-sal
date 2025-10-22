using System.ComponentModel.DataAnnotations.Schema;

namespace CCL.Infraestructure.DB.Entities.Producto
{
    [Table("Productos")]
    public class ProductoEntity
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int Quantity { get; set; }
    }
}
