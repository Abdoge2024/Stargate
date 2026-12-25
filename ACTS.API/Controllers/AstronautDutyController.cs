using StargateAPI.Business.Dtos;
using ACTS.API.Business.Repositories.interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ACTS.API.Business.Dtos;



namespace StargateAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AstronautDutyController : ControllerBase
    {
        private readonly IPerson _person;
        private readonly IAstronaut _astronaut;
        private readonly IMapper _mapper;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="person"></param>
        /// <param name="astronaut"></param>
        /// <param name="mapper"></param>
        public AstronautDutyController(IPerson person, IAstronaut astronaut, IMapper mapper)
        {
            _person = person;
            _astronaut = astronaut;
            _mapper = mapper;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpGet("{name}")]
        public async Task<IActionResult> GetAstronautDutiesByName(string name)
        {
            var person = await _person.GetPersonByName(name);
            if (person is null)
                return NotFound(new { message = $"'{name}' was not found." });

            var duties = await _astronaut.GetDutiesAsync(person.Id);
            return Ok(new
            {
                person = _mapper.Map<PersonAstronautDTO>(person),
                astronautDuties = _mapper.Map<List<AstronautDutyDTO>>(duties)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("")]
        public async Task<IActionResult> CreateAstronautDuty(
            [FromBody] AstronautDutyRequestDTO request)
        {
            var duty = await _astronaut.AddDutyAsync(
                request.Name, request.Rank, request.DutyTitle, request.DutyStartDate);

            return CreatedAtAction(nameof(GetAstronautDutiesByName),
                new { name = request.Name.Trim() }, new { id = duty.Id });
        }
    }
}