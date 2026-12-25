using ACTS.API.Business.Data.Entities;
using ACTS.API.Business.Dtos;
using ACTS.API.Business.Repositories.interfaces;
using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using StargateAPI.Business.Dtos;


namespace ACTS.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPerson _person;
        private readonly IMapper _mapper;

        public PersonController(IPerson person, IMapper mapper)
        {
            _person = person;
            _mapper = mapper;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet("")]
        public async Task<IActionResult> GetPeople()
        {
            var people = await _person.GetAllPersonAsync();
            return Ok(new { people = _mapper.Map<List<PersonAstronautDTO>>(people) });
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpGet("{name}")]
        public async Task<IActionResult> GetPersonByName(string name)
        {
            var person = await _person.GetPersonByName(name);
            if (person is null)
                return NotFound(new { message = $"'{name}' was not found." });

            return Ok(new { person = _mapper.Map<PersonAstronautDTO>(person) });
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost("")]
        public async Task<IActionResult> CreatePerson([FromBody] PersonNameRequest request)
        {
            var person = await _person.CreatePersonAsync(new Person { Name = request.Name });

            return CreatedAtAction(nameof(GetPersonByName),
                new { name = person.Name },
                new { person = _mapper.Map<PersonAstronautDTO>(person) });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("{name}")]
        public async Task<IActionResult> UpdatePerson(string name, [FromBody] PersonNameRequest request)
        {
            var person = await _person.UpdatePersonNameAsync(name, request.Name);
            return Ok(new { person = _mapper.Map<PersonAstronautDTO>(person) });
        }


    }
}