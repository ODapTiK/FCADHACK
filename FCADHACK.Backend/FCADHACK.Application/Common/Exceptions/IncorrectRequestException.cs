namespace FCADHACK
{
    public class IncorrectRequestException : Exception
    {
        public IncorrectRequestException(string name, object key) : base($"Request \"{name}\" ({key}) can not be processed. Incorrect information transmitted") { }
    }
}
