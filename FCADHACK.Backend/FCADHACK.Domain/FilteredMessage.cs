namespace FCADHACK
{
    public class FilteredMessage
    {
        public Guid Id { get; set; }
        public DateTime AdditionDateTime { get; set; }
        public long UserId { get; set; }
        public string SupportLevel { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Endpoint { get; set; } = string.Empty;
        public List<string> AdditionalInfo { get; set; } = [];

    }
}
