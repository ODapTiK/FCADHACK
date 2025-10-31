using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCADHACK
{
    [Route("Api/[controller]")]
    public class FiltrationRuleController : BaseController
    {
        [Authorize]
        [HttpPut]
        public async Task<ActionResult<List<Guid>>> UpdateFiltrationRulesConfiguration([FromBody] FiltrationRulesDTO filtrationRulesDTO)
        {
            foreach(var item in filtrationRulesDTO.Deleted)
            {
                var command = new RemoveFiltrationRuleCommand() { Name = item };
                await Mediator.Send(command);
            }

            var newFiltrationRulesId = new List<Guid>();
            foreach(var item in filtrationRulesDTO.Added)
            {
                var command = new AddFiltrationRuleCommand()
                {
                    Name = item.Name,
                    RegularExpression = item.RegularExpression,
                    IsActive = item.IsActive,
                    FiltrationType = item.FiltrationType
                };
                newFiltrationRulesId.Add(await Mediator.Send(command));
            }

            foreach(var item in filtrationRulesDTO.Changed)
            {
                var command = new UpdateFiltrationRuleCommand()
                {
                    Name = item.Name,
                    RegularExpression = item.RegularExpression,
                    IsActive = item.IsActive,
                    FiltrationType = item.FiltrationType
                };
                await Mediator.Send(command);
            }


            return Ok(newFiltrationRulesId);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<FiltrationRulesVM>> GetFiltrationRules()
        {
            var query = new GetFiltrationRulesQuery();
            var vm = await Mediator.Send(query);

            return Ok(vm);
        }
    }
}
