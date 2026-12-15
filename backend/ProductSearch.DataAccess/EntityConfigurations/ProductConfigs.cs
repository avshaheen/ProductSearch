using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductSearch.Domain.Entities;

namespace ProductSearch.DataAccess.EntityConfigurations;

public class ProductConfigs : IEntityTypeConfiguration<Product>
{
    /// <summary>Size of the embeddings made by the "nomic-embed-text" model.</summary>
    public const int EmbeddingSize = 768;

    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Category).HasMaxLength(60).IsRequired();
        builder.Property(p => p.Brand).HasMaxLength(60).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(4000).IsRequired();
        builder.Property(p => p.Price).HasPrecision(10, 2); // numeric(10,2): up to 99,999,999.99

        builder.Property(p => p.Embedding)
            .HasColumnType($"vector({EmbeddingSize})")
            .IsRequired();

        // HNSW index = fast "find the most similar vectors" search (cosine distance).
        builder.HasIndex(p => p.Embedding)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops");

        // Normal index for the category filter.
        builder.HasIndex(p => p.Category);
    }
}
