using ACTS.API.Business.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data;
using static ACTS.API.Business.Data.Entities.Loggers;

namespace ACTS.API.Business.Data.DbStrContext
{
    public class StargateDbContext : DbContext
    {
        /// <summary>
        /// tables and connection
        /// </summary>
        public IDbConnection Connection => Database.GetDbConnection();
        public DbSet<Person> People { get; set; }
        public DbSet<AstronautDetail> AstronautDetails { get; set; }
        public DbSet<AstronautDuty> AstronautDuties { get; set; }

        public DbSet<ProcessLog> ProcessLogs => Set<ProcessLog>();

        public StargateDbContext(DbContextOptions<StargateDbContext> options)
        : base(options)
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StargateDbContext).Assembly);

            SeedData(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }
        /// <summary>
        /// populate the database 
        /// </summary>
        /// <param name="modelBuilder"></param>
        private static void SeedData(ModelBuilder modelBuilder)
        {
            //add seed data
            //add seed data
            modelBuilder.Entity<Person>().HasData(
                new Person { Id = 1, Name = "John Doe" },
                new Person { Id = 2, Name = "Jane Doe" },
                new Person { Id = 3, Name = "Maria Lopez" },
                new Person { Id = 4, Name = "David Chen" },
                new Person { Id = 5, Name = "Sarah Johnson" },
                new Person { Id = 6, Name = "Michael Brown" },
                new Person { Id = 7, Name = "Emily Davis" }
            );

            modelBuilder.Entity<AstronautDetail>().HasData(
                new AstronautDetail { Id = 1, PersonId = 1, CurrentRank = "1LT", CurrentDutyTitle = "Commander", CareerStartDate = new DateTime(2020, 1, 1) },
                new AstronautDetail { Id = 2, PersonId = 3, CurrentRank = "LTC", CurrentDutyTitle = "Commander", CareerStartDate = new DateTime(2015, 6, 1) },
                new AstronautDetail { Id = 3, PersonId = 4, CurrentRank = "COL", CurrentDutyTitle = "RETIRED", CareerStartDate = new DateTime(2008, 2, 1), CareerEndDate = new DateTime(2022, 12, 31) },
                new AstronautDetail { Id = 4, PersonId = 5, CurrentRank = "CPT", CurrentDutyTitle = "Payload Specialist", CareerStartDate = new DateTime(2024, 4, 1) },
                new AstronautDetail { Id = 5, PersonId = 7, CurrentRank = "CPT", CurrentDutyTitle = "Pilot", CareerStartDate = new DateTime(2019, 9, 1) }
            );

            modelBuilder.Entity<AstronautDuty>().HasData(
                // John Doe
                new AstronautDuty { Id = 1, PersonId = 1, Rank = "1LT", DutyTitle = "Commander", DutyStartDate = new DateTime(2020, 1, 1) },

                // Maria Lopez
                new AstronautDuty { Id = 2, PersonId = 3, Rank = "CPT", DutyTitle = "Pilot", DutyStartDate = new DateTime(2015, 6, 1), DutyEndDate = new DateTime(2018, 3, 14) },
                new AstronautDuty { Id = 3, PersonId = 3, Rank = "MAJ", DutyTitle = "Mission Specialist", DutyStartDate = new DateTime(2018, 3, 15), DutyEndDate = new DateTime(2021, 8, 31) },
                new AstronautDuty { Id = 4, PersonId = 3, Rank = "LTC", DutyTitle = "Commander", DutyStartDate = new DateTime(2021, 9, 1) },

                // David Chen (retired)
                new AstronautDuty { Id = 5, PersonId = 4, Rank = "MAJ", DutyTitle = "Pilot", DutyStartDate = new DateTime(2008, 2, 1), DutyEndDate = new DateTime(2014, 5, 31) },
                new AstronautDuty { Id = 6, PersonId = 4, Rank = "COL", DutyTitle = "Commander", DutyStartDate = new DateTime(2014, 6, 1), DutyEndDate = new DateTime(2022, 12, 31) },
                new AstronautDuty { Id = 7, PersonId = 4, Rank = "COL", DutyTitle = "RETIRED", DutyStartDate = new DateTime(2023, 1, 1) },

                // Sarah Johnson
                new AstronautDuty { Id = 8, PersonId = 5, Rank = "CPT", DutyTitle = "Payload Specialist", DutyStartDate = new DateTime(2024, 4, 1) },

                // Emily Davis
                new AstronautDuty { Id = 9, PersonId = 7, Rank = "1LT", DutyTitle = "Flight Engineer", DutyStartDate = new DateTime(2019, 9, 1), DutyEndDate = new DateTime(2023, 6, 30) },
                new AstronautDuty { Id = 10, PersonId = 7, Rank = "CPT", DutyTitle = "Pilot", DutyStartDate = new DateTime(2023, 7, 1) }
            );
        }
    }
}
