namespace FCADHACK
{
    public class ForbiddenOriginException : Exception
    {
        public ForbiddenOriginException(string name, object key) : base($"The source \"{name}\"-{key} is not allowed to send data to the server") { }
    }
}
