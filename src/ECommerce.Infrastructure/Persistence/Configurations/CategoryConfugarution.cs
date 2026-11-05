using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class CategoryConfugarution : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("categories");

            //Primary Key
            builder.HasKey(c => c.Id);

            //Category Name
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            //Category Description
            builder.Property(c => c.Description);

            //Category name must be unique
            builder.HasIndex(c => c.Name).IsUnique();
        }
    }
}
