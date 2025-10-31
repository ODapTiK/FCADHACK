namespace FCADHACK
{
    public class RedisConnectionException : Exception
    {
        public RedisConnectionException(string name, object key) : base($"An error occured while redis service \"{name}\"/{key} processing") { }
    }
}
