using ACTS.API.Business.Data.DbStrContext;
using ACTS.API.Business.Data.Entities;
using ACTS.API.Business.Repositories.interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ACTS.API.Business.Repositories.Implementations
{
    public class PersonRepository : IPerson
    {
        private readonly StargateDbContext _context;

        public PersonRepository(StargateDbContext context)
        {
          _context=context;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="person"></param>
        /// <returns></returns>
        public async  Task<Person> CreatePersonAsync(Person person)
        {
            ArgumentNullException.ThrowIfNull(person);
            var name = await ValidateNewNameAsync(person.Name);

            // Copy only the name, so no astronaut records are created (rule 2)
            var newPerson = new Person { Name = name };
            _context.People.Add(newPerson);
            await _context.SaveChangesAsync();
            return newPerson;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async  Task<IEnumerable<Person>> GetAllPersonAsync()
        {
            return await _context.People
            .AsNoTracking()
            .Include(p => p.AstronautDetail) // non-astronauts are still included
            .OrderBy(p => p.Name)
            .ToListAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="personId"></param>
        /// <returns></returns>
        public async Task<Person?> GetAPersonIdAsync(int personId)
        {
            return await _context.People
           .AsNoTracking()
           .Include(p => p.AstronautDetail)
           .SingleOrDefaultAsync(p => p.Id == personId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<Person?> GetPersonByName(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            name = name.Trim();

            return await _context.People
                .AsNoTracking()
                .Include(p => p.AstronautDetail)
                .SingleOrDefaultAsync(p => p.Name == name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="currentName"></param>
        /// <param name="newName"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public async Task<Person> UpdatePersonNameAsync(string currentName, string newName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(currentName);
            currentName = currentName.Trim();

            // Detail is included so the response still shows rank and title
            var person = await _context.People
                .Include(p => p.AstronautDetail)
                .SingleOrDefaultAsync(p => p.Name == currentName)
                ?? throw new KeyNotFoundException($"'{currentName}' was not found.");

            person.Name = await ValidateNewNameAsync(newName, person.Id);
            await _context.SaveChangesAsync();
            return person;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="ignoreId"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        //  names are required and unique
        private async Task<string> ValidateNewNameAsync(string name, int? ignoreId = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            name = name.Trim();

            if (name.Length > 200)
                throw new ArgumentException("Name can't be longer than 200 characters.");

            if (await _context.People.AnyAsync(p => p.Name == name && p.Id != ignoreId))
                throw new InvalidOperationException($"'{name}' already exists.");

            return name;
        }
    }
}
