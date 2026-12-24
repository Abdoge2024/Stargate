using ACTS.API.Business.Data.Entities;
using ACTS.API.Business.Repositories.interfaces;

namespace ACTS.API.Business.Repositories.Implementations
{
    public class PersonRepository : IPerson
    {
        public Task<Person> CreatePersonAsync(Person person)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Person>> GetAllPersonAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Person>> GetAPersonIdAsync(int person)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Person>> GetPersonByName(string person)
        {
            throw new NotImplementedException();
        }
    }
}
