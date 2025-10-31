using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace FCADHACK
{
    [Route("Api/[controller]")]
    public class AdminController : BaseController
    {
        private readonly IMapper _Mapper;
        public AdminController(IMapper mapper) => _Mapper = mapper;


        [HttpGet("Auth")]
        public async Task<ActionResult<string>> AuthetificateAdmin([FromQuery] AuthAdminDTO authAdminDTO)
        {
            var query = _Mapper.Map<AdminAuthentificationQuery>(authAdminDTO);
            var token = await Mediator.Send(query);
            return Ok(token);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> AddAdmin([FromBody] AddAdminDTO addAdminDTO)
        {
            var command = _Mapper.Map<AddAdminCommand>(addAdminDTO);
            var AdminId = await Mediator.Send(command);
            return Ok(AdminId);
        }

        [HttpDelete("{login}")]
        public async Task<IActionResult> RemoveAdmin(string login)
        {
            var command = new RemoveAdminCommand() { Login = login };
            await Mediator.Send(command);
            return NoContent();
        }
    }
}
