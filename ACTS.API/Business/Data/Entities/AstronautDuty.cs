using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ACTS.API.Business.Data.Entities
{
    /// <summary>
    /// 
    /// </summary>
    [Table("AstronautDuty")]
    public class AstronautDuty
    {
        public int Id { get; set; }

        public int PersonId { get; set; }

        public string Rank { get; set; } = string.Empty;

        public string DutyTitle { get; set; } = string.Empty;

        public DateTime DutyStartDate { get; set; }

       
        public DateTime? DutyEndDate { get; set; }

        public virtual Person Person { get; set; } = null!;
    }
    /// <summary>
    /// 
    /// </summary>
    public class AstronautDutyConfiguration : IEntityTypeConfiguration<AstronautDuty>
    {
        public void Configure(EntityTypeBuilder<AstronautDuty> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.Rank).IsRequired().HasMaxLength(50);
            builder.Property(x => x.DutyTitle).IsRequired().HasMaxLength(100);
            builder.Property(x => x.DutyStartDate).HasColumnType("date");
            builder.Property(x => x.DutyEndDate).HasColumnType("date");

            // Rules 3 and 4: only one current duty per person
            builder.HasIndex(x => x.PersonId, "UX_AstronautDuty_Current")
                .IsUnique()
                .HasFilter("[DutyEndDate] IS NULL");

            // No two duties starting on the same day
            builder.HasIndex(x => new { x.PersonId, x.DutyStartDate }).IsUnique();

            // A duty can't end before it starts
            builder.ToTable(t => t.HasCheckConstraint(
                "CK_AstronautDuty_Dates",
                "[DutyEndDate] IS NULL OR [DutyEndDate] >= [DutyStartDate]"));
        }
    }
}