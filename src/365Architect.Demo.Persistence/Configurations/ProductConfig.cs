using _365Architect.Demo.Domain.Constants;
using _365Architect.Demo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _365Architect.Demo.Persistence.Configurations
{
    /// <summary>
    /// EF core configuration for <see cref="Product"/>
    /// </summary>
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Description).HasColumnName(ProductConst.FIELD_DESCRIPTION).HasMaxLength(ProductConst.DESCRIPTION_MAX_LENGTH);
            builder.Property(x => x.Title).HasColumnName(ProductConst.FIELD_TITLE).HasMaxLength(ProductConst.TITLE_MAX_LENGTH);
            builder.Property(x => x.DueDate).HasColumnName(ProductConst.FIELD_DUE_DATE);

            builder.ToTable(ProductConst.TABLE_NAME);
        }
    }
}