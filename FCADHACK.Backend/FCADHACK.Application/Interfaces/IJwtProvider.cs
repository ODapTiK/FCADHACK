namespace FCADHACK
{
    public interface IJwtProvider
    {
        public string GenerateAccessToken(Admin admin);
    }
}
