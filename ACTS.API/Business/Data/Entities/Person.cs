using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ACTS.API.Business.Data.Entities
{
    /// <summary>
    /// 
    /// </summary>
    [Table("Person")]
    public class Person
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public virtual AstronautDetail? AstronautDetail { get; set; }

        public virtual ICollection<AstronautDuty> AstronautDuties { get; set; } = new HashSet<AstronautDuty>();

    }
    /// <summary>
    /// 
    /// </summary>
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            // Rule 1: a person is uniquely identified by name
            builder.Property(x => x.Name).IsRequired().HasMaxLength(200).UseCollation("SQL_Latin1_General_CP1_CI_AS"); // CI = case-insensitive;
            builder.HasIndex(x => x.Name).IsUnique();
          

            builder.HasOne(z => z.AstronautDetail)
                .WithOne(z => z.Person)
                .HasForeignKey<AstronautDetail>(z => z.PersonId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(z => z.AstronautDuties)
                .WithOne(z => z.Person)
                .HasForeignKey(z => z.PersonId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
