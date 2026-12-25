using ACTS.API.Business.Data.Entities;
using ACTS.API.Business.Dtos;
using AutoMapper;
using StargateAPI.Business.Dtos;

namespace ACTS.API.Mapper
{ 
    public class ActsProfile : Profile
    {
       /// <summary>
       /// 
       /// </summary>
        public ActsProfile()
        {
            // Names match, so no extra rules are needed
            CreateMap<AstronautDuty, AstronautDutyDTO>();

            CreateMap<Person, PersonAstronautDTO>()
               .ForMember(d => d.PersonId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.CurrentRank, o => o.MapFrom(s =>
                    s.AstronautDetail == null ? null : s.AstronautDetail.CurrentRank))
                .ForMember(d => d.CurrentDutyTitle, o => o.MapFrom(s =>
                    s.AstronautDetail == null ? null : s.AstronautDetail.CurrentDutyTitle))
                .ForMember(d => d.CareerStartDate, o => o.MapFrom(s =>
                    s.AstronautDetail == null ? (DateTime?)null : s.AstronautDetail.CareerStartDate))
                .ForMember(d => d.CareerEndDate, o => o.MapFrom(s =>
                    s.AstronautDetail == null ? (DateTime?)null : s.AstronautDetail.CareerEndDate));
        }
    }
}
