using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo.Restuarants.Infrastructure.PostgreSQL.Entities;

[EntityTypeConfiguration(typeof(BusinessHourEntityConfiguration))]
public class BusinessHourEntity : EntityBase
{
    public string RestuarantId { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = string.Empty;
    public string OpenTime { get; set; } = string.Empty;
    public string CloseTime { get; set; } = string.Empty;
}

public class BusinessHourEntityConfiguration : IEntityTypeConfiguration<BusinessHourEntity>
{
    public void Configure(EntityTypeBuilder<BusinessHourEntity> builder)
    {
        builder.ToTable("restuaranthours");

        builder.HasKey(x => x.Id);
        builder.Property(_ => _.Id).HasColumnName("id").IsRequired().HasMaxLength(50);

        builder.Property(_ => _.RestuarantId).HasColumnName("restuarantid").IsRequired().HasMaxLength(50);
        builder.Property(_ => _.DayOfWeek).HasColumnName("dayofweek").IsRequired().HasMaxLength(10);
        builder.Property(_ => _.OpenTime).HasColumnName("opentime").IsRequired().HasMaxLength(10);
        builder.Property(_ => _.CloseTime).HasColumnName("closetime").HasMaxLength(10);
    }
}