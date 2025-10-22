namespace CCL.Infraestructure.Repositorio.Producto
{
    public interface IProductoRepository
    {
        int Id { get; set; }
        string Name { get; set; }
        int Quantity { get; set; }
    }
}
