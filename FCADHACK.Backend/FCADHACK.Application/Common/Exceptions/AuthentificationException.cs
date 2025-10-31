namespace FCADHACK
{
    public class AuthentificationException : Exception
    {
        public AuthentificationException(string name, object key) : base($"Using an incorrect password when trying to gain access to the system") { }
    }
}
