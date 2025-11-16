using _365Architect.Demo.Domain.Constants;
using _365Architect.Demo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _365Architect.Demo.Persistence.Configurations
{
    /// <summary>
    /// EF core configuration for <see cref="Category"/>
    /// </summary>
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Description).HasColumnName(CategoryConst.FIELD_DESCRIPTION).HasMaxLength(CategoryConst.DESCRIPTION_MAX_LENGTH);
            builder.Property(x => x.Title).HasColumnName(CategoryConst.FIELD_TITLE).HasMaxLength(CategoryConst.TITLE_MAX_LENGTH);
            builder.Property(x => x.DueDate).HasColumnName(CategoryConst.FIELD_DUE_DATE);

            builder.ToTable(CategoryConst.TABLE_NAME);
        }
    }
}