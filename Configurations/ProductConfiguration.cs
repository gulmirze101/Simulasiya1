using Microsoft.EntityFrameworkCore;
using Simulation_1.Models;

namespace Simulation_1.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Product> builder)
        {
            builder.Property(p=>p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p=>p.Price).IsRequired().HasPrecision(18,2);
            builder.Property(p=>p.Description).IsRequired().HasMaxLength(500);
            builder.Property(p=>p.ImageUrl).IsRequired().HasMaxLength(1000);
            builder.Property(p=>p.Rating).IsRequired();
            builder.ToTable(x => x.HasCheckConstraint("CK_Product_Price", "Price>=0"));
            builder.ToTable(x => x.HasCheckConstraint("CK_Product_Rating", "Rating>=0 AND Rating<=5"));
            builder.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
