using AutoMapper;
using DemoAutoMapper.Data.DTO;
using DemoAutoMapper.Data.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DemoAutoMapper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]


    public class PersonController : ControllerBase
    {
        private readonly IPersonRepo _repo;
        private readonly IMapper _mapper;

        public PersonController(IPersonRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet("{id}")]

        public IActionResult GetPerson(int id)
        {
            var person = _repo.GetPersonById(id);

            PersonDTO personDTO = _mapper.Map<PersonDTO>(person);

            return Ok(personDTO);
        }
    }
}
