using ACTS.API.Business.Repositories.interfaces;
using StargateAPI.Business.Dtos;

namespace ACTS.API.Business.Repositories.Implementations
{
    public class AstronautRepository : IAstronaut
    {
        public Task<PersonAstronaut> CreatePersonAstronautAsync(PersonAstronaut patient)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PersonAstronaut>> GetPersonAstronautDutyAsync()
        {
            throw new NotImplementedException();
        }
    }
}
