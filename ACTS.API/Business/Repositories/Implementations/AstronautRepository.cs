using ACTS.API.Business.Data.DbStrContext;
using ACTS.API.Business.Data.Entities;
using ACTS.API.Business.Repositories.interfaces;
using Microsoft.EntityFrameworkCore;

namespace ACTS.API.Business.Repositories.Implementations
{
    public class AstronautRepository : IAstronaut
    {
        private const string Retired = "RETIRED";
        private readonly StargateDbContext _context;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public AstronautRepository(StargateDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="personId"></param>
        /// <returns></returns>
        public async Task<List<AstronautDuty>> GetDutiesAsync(int personId)
        {
            return await _context.AstronautDuties
                .AsNoTracking()
                .Where(d => d.PersonId == personId)
                .OrderByDescending(d => d.DutyStartDate)
                .ToListAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="rank"></param>
        /// <param name="dutyTitle"></param>
        /// <param name="startDate"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="KeyNotFoundException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task<AstronautDuty> AddDutyAsync(
            string name, string rank, string dutyTitle, DateTime startDate)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(rank);
            ArgumentException.ThrowIfNullOrWhiteSpace(dutyTitle);
            if (startDate == default)
                throw new ArgumentException("Start date is required.");

            name = name.Trim();
            rank = rank.Trim();
            dutyTitle = dutyTitle.Trim();
            var start = startDate.Date;

            // Rule 6
            var isRetiring = dutyTitle.Equals(Retired, StringComparison.OrdinalIgnoreCase);
            if (isRetiring) dutyTitle = Retired;

            await using var tx = await _context.Database.BeginTransactionAsync();

            var person = await _context.People
                .Include(p => p.AstronautDetail)
                .Include(p => p.AstronautDuties)
                .SingleOrDefaultAsync(p => p.Name == name)
                ?? throw new KeyNotFoundException($"'{name}' was not found.");

            // Rules 3 and 4
            var current = person.AstronautDuties.SingleOrDefault(d => d.DutyEndDate == null);
            if (current != null)
            {
                if (current.DutyTitle == Retired)
                    throw new InvalidOperationException($"'{name}' is already retired.");
                if (start <= current.DutyStartDate)
                    throw new InvalidOperationException("The new duty must start after the current duty.");

                // Rule 5
                current.DutyEndDate = start.AddDays(-1);
                await _context.SaveChangesAsync();
            }

            var duty = new AstronautDuty
            {
                PersonId = person.Id,
                Rank = rank,
                DutyTitle = dutyTitle,
                DutyStartDate = start
            };
            _context.AstronautDuties.Add(duty);

            // Rule 2: created only with the first duty
            person.AstronautDetail ??= new AstronautDetail { CareerStartDate = start };
            person.AstronautDetail.CurrentRank = rank;
            person.AstronautDetail.CurrentDutyTitle = dutyTitle;

            // Rule 7
            person.AstronautDetail.CareerEndDate = isRetiring ? start.AddDays(-1) : null;

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return duty;
        }
    }
}
