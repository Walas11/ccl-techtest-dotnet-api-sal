using CCL.Infraestructure.DB.Entities.Producto;
using Microsoft.EntityFrameworkCore;

namespace CCL.Infraestructure.DB.Context
{
    public class CCLContext : DbContext
    {
        public CCLContext(DbContextOptions<CCLContext> options) : base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

        }

        #region DBSets
        public virtual DbSet<ProductoEntity> Producto { get; set; }

        #endregion
    }
}
