using DocumentValidator.Domain.DocumentModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentValidator.Infrastructure.Persistence.Configurations;

public sealed class DocumentModelGroupConfiguration : IEntityTypeConfiguration<DocumentModelGroup>
{
    public void Configure(EntityTypeBuilder<DocumentModelGroup> builder)
    {
        builder.ToTable("document_model_groups");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(64).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(256).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active");
        builder.HasIndex(x => x.Code).IsUnique();
    }
}
