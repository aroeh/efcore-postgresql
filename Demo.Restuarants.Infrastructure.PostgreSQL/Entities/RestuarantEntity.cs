using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo.Restuarants.Infrastructure.PostgreSQL.Entities;

[EntityTypeConfiguration(typeof(RestuarantEntityConfiguration))]
public class RestuarantEntity : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string CuisineType { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string Phone { get; set; } = string.Empty;

    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
}

public class RestuarantEntityConfiguration : IEntityTypeConfiguration<RestuarantEntity>
{
    public void Configure(EntityTypeBuilder<RestuarantEntity> builder)
    {
        builder.ToTable("restuarants");

        builder.HasKey(x => x.Id);
        builder.Property(_ => _.Id).HasColumnName("id").IsRequired().HasMaxLength(50);

        builder.Property(_ => _.Name).HasColumnName("name").IsRequired().HasMaxLength(50);
        builder.Property(_ => _.CuisineType).HasColumnName("cuisinetype").IsRequired().HasMaxLength(30);
        builder.Property(_ => _.Website).HasColumnName("website").HasMaxLength(100);
        builder.Property(_ => _.Phone).HasColumnName("phone").HasMaxLength(20);

        builder.Property(_ => _.Street).HasColumnName("street").IsRequired().HasMaxLength(150);
        builder.Property(_ => _.City).HasColumnName("city").IsRequired().HasMaxLength(100);
        builder.Property(_ => _.State).HasColumnName("state").IsRequired().HasMaxLength(2);
        builder.Property(_ => _.Country).HasColumnName("country").IsRequired().HasMaxLength(100);
        builder.Property(_ => _.ZipCode).HasColumnName("zipcode").IsRequired().HasMaxLength(10);
    }
}