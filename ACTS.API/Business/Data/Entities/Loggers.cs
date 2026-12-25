using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ACTS.API.Business.Data.Entities
{
    public class Loggers
    {
        /// <summary>
        /// 
        /// </summary>
        [Table("ProcessLog")]
        public class ProcessLog
        {
            public int Id { get; set; }
            public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

            [MaxLength(20)]
            public required string Level { get; set; }    // Success or Error

            [MaxLength(100)]
            public required string Process { get; set; }  // e.g. CreateAstronautDuty

            public required string Message { get; set; }
            public string? Exception { get; set; }
        }
        /// <summary>
        /// 
        /// </summary>
        public class ProcessLogConfiguration : IEntityTypeConfiguration<ProcessLog>
        {
            public void Configure(EntityTypeBuilder<ProcessLog> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Level).IsRequired().HasMaxLength(20);
                builder.Property(x => x.Process).IsRequired().HasMaxLength(100);
                builder.Property(x => x.Message).IsRequired();
                builder.HasIndex(x => x.CreatedUtc);
            }
        }
    }
}