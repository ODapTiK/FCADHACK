using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCADHACK
{
    [Route("Api/[controller]")]
    public class DataSourceController : BaseController
    {
        [Authorize]
        [HttpPut]
        public async Task<ActionResult<List<Guid>>> UpdateDataSourceConfiguration([FromBody] DataSourcesDTO dataSourceDTO)
        {
            foreach(var item in dataSourceDTO.Deleted)
            {
                var command = new RemoveDataSourceCommand() { Name = item };
                await Mediator.Send(command);
            }


            var newDataSourcesId = new List<Guid>();

            foreach(var item in dataSourceDTO.Added)
            {
                var command = new AddDataSourceCommand()
                {
                    Name = item.Name,
                    Source = item.Source,
                    IsActive = item.IsActive,
                };
                newDataSourcesId.Add(await Mediator.Send(command));
            }

            foreach(var item in dataSourceDTO.Changed)
            {
                var command = new UpdateDataSourceCommand()
                {
                    Name = item.Name,
                    Source = item.Source,
                    IsActive = item.IsActive
                };
                await Mediator.Send(command);
            }

            return Ok(newDataSourcesId);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<DataSourcesVM>> GetDataSources()
        {
            var query = new GetSourcesQuery();
            var vm = await Mediator.Send(query);
            return Ok(vm);
        }
    }
}
