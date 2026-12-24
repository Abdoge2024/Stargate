using ACTS.API.Business.Data.Entities;
using StargateAPI.Business.Dtos;

namespace ACTS.API.Business.Repositories.interfaces
{
    public interface IAstronaut
    {
        Task<IEnumerable<PersonAstronaut>> GetPersonAstronautDutyAsync();

        Task<PersonAstronaut> CreatePersonAstronautAsync(PersonAstronaut patient);


    }

}