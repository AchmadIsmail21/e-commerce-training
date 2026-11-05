using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder) {
            builder.ToTable("products");

            //Primary Key
            builder.HasKey(p => p.Id);

            //Product Name
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            //Product Description
            builder.Property(p => p.Description)
                .HasMaxLength(1000);

            //Product Price
            builder.Property(p => p.Price)
                .HasPrecision(18, 2);

            //Product Stock
            builder.Property(p => p.Stock)
                .IsRequired();

            //Relationship: Product has one Category, Category has many Products
            builder.HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            //Index on CategoryId for faster queries
            builder.HasIndex(p => p.CategoryId);
        }
    }
}
