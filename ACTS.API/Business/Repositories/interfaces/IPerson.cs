using ACTS.API.Business.Data.Entities;

namespace ACTS.API.Business.Repositories.interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPerson
    {
        Task<IEnumerable<Person>> GetAllPersonAsync();


        Task<Person?> GetAPersonIdAsync(int personId);


        Task<Person?> GetPersonByName(string name);

        Task<Person> CreatePersonAsync(Person person);

        Task<Person> UpdatePersonNameAsync(string currentName, string newName);
    }
}
