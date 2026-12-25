using ACTS.API.Business.Data.Entities;
using StargateAPI.Business.Dtos;

namespace ACTS.API.Business.Repositories.interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IAstronaut
    {
        Task<List<AstronautDuty>> GetDutiesAsync(int personId);
        Task<AstronautDuty> AddDutyAsync(string name, string rank, string dutyTitle, DateTime startDate);

    }

}