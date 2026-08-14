using DocumentValidator.Domain.DocumentModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocumentValidator.Infrastructure.Persistence.Configurations;

public sealed class DocumentModelConfiguration : IEntityTypeConfiguration<DocumentModel>
{
    public void Configure(EntityTypeBuilder<DocumentModel> builder)
    {
        builder.ToTable("document_models");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(64).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(256).IsRequired();
        builder.Property(x => x.IsRequired).HasColumnName("is_required");
        builder.Property(x => x.ExpectedOccurrences).HasColumnName("expected_occurrences");
        builder.Property(x => x.ContentSignature).HasColumnName("content_signature");
        builder.Property(x => x.IsActive).HasColumnName("is_active");
        builder.HasIndex(x => x.Code).IsUnique();
    }
}
