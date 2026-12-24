using ACTS.API.Business.Data.Entities;

namespace ACTS.API.Business.Repositories.interfaces
{
    public interface IPerson
    {
        Task<IEnumerable<Person>> GetAllPersonAsync();

     
        Task<IEnumerable<Person>> GetAPersonIdAsync(int person);


        Task<IEnumerable<Person>> GetPersonByName(string person);

        Task<Person> CreatePersonAsync(Person person);
    }
}
