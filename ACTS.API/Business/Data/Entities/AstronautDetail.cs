using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ACTS.API.Business.Data.Entities
{
    /// <summary>
    /// 
    /// </summary>
    [Table("AstronautDetail")]
    public class AstronautDetail
    {
        public int Id { get; set; }

        public int PersonId { get; set; }

        public string CurrentRank { get; set; } = string.Empty;

        public string CurrentDutyTitle { get; set; } = string.Empty;

        public DateTime CareerStartDate { get; set; }

        // Null until retired (rule 7)
        public DateTime? CareerEndDate { get; set; }

        public virtual Person Person { get; set; } = null!;
    }
    /// <summary>
    /// 
    /// </summary>

    public class AstronautDetailConfiguration : IEntityTypeConfiguration<AstronautDetail>
    {
        public void Configure(EntityTypeBuilder<AstronautDetail> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            // Keep these lengths the same as AstronautDuty
            builder.Property(x => x.CurrentRank).IsRequired().HasMaxLength(50);
            builder.Property(x => x.CurrentDutyTitle).IsRequired().HasMaxLength(100);
            builder.Property(x => x.CareerStartDate).HasColumnType("date");
            builder.Property(x => x.CareerEndDate).HasColumnType("date");
        }
    }
}
