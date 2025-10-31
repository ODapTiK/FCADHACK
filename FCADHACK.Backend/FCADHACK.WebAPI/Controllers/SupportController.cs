using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace FCADHACK
{
    [Route("Api/[controller]")]
    public class SupportController : BaseController
    {
        private readonly IFCADHACKDbContext _dbContext;
        private readonly IFCADHACKDbContext _dbContext2;
        public SupportController(IFCADHACKDbContext dbContext, IFCADHACKDbContext dbContext2)
        {
            _dbContext = dbContext;
            _dbContext2 = dbContext2;
        }

        [HttpPost]
        [RestrictOrigin]
        public async Task<ActionResult<EncryptedMessage>> AddFilteredMessage([FromBody] AddMessageDTO messageDTO)
        {
            var rulesQuery = new GetFiltrationRulesQuery();
            var rules = await Mediator.Send(rulesQuery);

            var encryptedMessage = messageDTO.Message;
            var encryptedSupportLevel = messageDTO.SupportLevel;
            var encryptedLogin = messageDTO.Login;
            var encryptedEmail = messageDTO.Email;
            var encryptedEndpoint = messageDTO.Endpoint;
            var encryptedAdditionalInfoDictionary = messageDTO.AdditionalInfo;
            var AdditionDateTime = DateTimeOffset.FromUnixTimeSeconds(long.Parse(messageDTO.Timestamp)).UtcDateTime;
            List<string> encryptedAdditionalInfo = encryptedAdditionalInfoDictionary.Values.ToList();

            var allowedOrigins = await _dbContext2.DataSources.Select(x => x.Source).ToListAsync();
            if (!allowedOrigins.Contains(encryptedEndpoint)) throw new ForbiddenOriginException(nameof(AddMessageDTO), messageDTO.Endpoint);

            foreach (var rule in rules.FiltrationRules)
            {
                string pattern = rule.RegularExpression.Replace("\\\\", "\\");
                string filtrationType = rule.FiltrationType;

                switch (filtrationType)
                {
                    case "filter":
                        foreach (var data in encryptedAdditionalInfo)
                        {
                            if (Regex.IsMatch(data, pattern)) return new EncryptedMessage();
                        }
                        if (Regex.IsMatch(encryptedMessage, pattern) ||
                            Regex.IsMatch(encryptedSupportLevel, pattern) ||
                            Regex.IsMatch(encryptedLogin, pattern) ||
                            Regex.IsMatch(encryptedEmail, pattern) ||
                            Regex.IsMatch(encryptedEndpoint, pattern)) return new EncryptedMessage();
                        break;
                    case "deleting":
                        foreach(var data in encryptedAdditionalInfo)
                        {
                            Regex.Replace(data, pattern, "");
                        }
                        encryptedSupportLevel = Regex.Replace(encryptedSupportLevel, pattern, "");
                        encryptedMessage = Regex.Replace(encryptedMessage, pattern, "");
                        encryptedLogin = Regex.Replace(encryptedLogin, pattern, "");
                        encryptedEndpoint = Regex.Replace(encryptedEndpoint, pattern, "");
                        encryptedEmail = Regex.Replace(encryptedEmail, pattern, "");
                        break;
                    case "masking":
                        foreach (var data in encryptedAdditionalInfo)
                        {
                            Regex.Replace(data, pattern, "****************");
                        }
                        encryptedSupportLevel = Regex.Replace(encryptedSupportLevel, pattern, "****************");
                        encryptedMessage = Regex.Replace(encryptedMessage, pattern, "****************");
                        encryptedLogin = Regex.Replace(encryptedLogin, pattern, "****************");
                        encryptedEndpoint = Regex.Replace(encryptedEndpoint, pattern, "****************");
                        encryptedEmail = Regex.Replace(encryptedEmail, pattern, "****************");
                        break;
                    default: throw new IncorrectRequestException(nameof(AddMessageDTO), filtrationType);
                }
            }
            
            var addMessageCommand = new AddFilteredMessageCommand()
            {
                Message = messageDTO.Message,
                SupportLevel = messageDTO.SupportLevel,
                UserId = messageDTO.UserId,
                Login = messageDTO.Login,
                Email = messageDTO.Email,
                Endpoint = messageDTO.Endpoint,
                AdditionalInfo = messageDTO.AdditionalInfo.Values.ToList(),
                AdditionDateTime = AdditionDateTime
            };

            var encryptedUserMessage = new EncryptedMessage()
            {
                Message = encryptedMessage,
                SupportLevel = encryptedSupportLevel,
                UserId = messageDTO.UserId,
                Login = encryptedLogin,
                Email = encryptedEmail,
                Endpoint = encryptedEndpoint,
                AdditionalInfo = encryptedAdditionalInfo,
                AdditionDateTime = AdditionDateTime
            };
            

            return Ok(encryptedUserMessage);
            
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<FilteredMessageLogVM>> GetFilteredMessagesLog()
        {
            var query = new GetFilteredMessageLogQuery();
            var vm = await Mediator.Send(query);
            vm.FilteredMessageLog.OrderByDescending(x => x.AdditionDateTime).ToList();
            return Ok(vm);
        }

        [Authorize]
        [HttpDelete("{UserId}")]
        public async Task<IActionResult> DeleteMessageFromMessagesLog(long UserId)
        {
            var command = new RemoveMessageCommand()
            {
                UserId = UserId
            };
            await Mediator.Send(command);
            return NoContent();
        }
    }
}
