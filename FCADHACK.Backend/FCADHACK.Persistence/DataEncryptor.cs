namespace FCADHACK
{
    public class DataEncryptor : IDataEncryptor
    {
        public string GenerateEncryptedData(string data)
        {
            return BCrypt.Net.BCrypt.EnhancedHashPassword(data);
        }

        public bool VerifyData(string encryptedData, string data)
        {
            return BCrypt.Net.BCrypt.EnhancedVerify(data, encryptedData);
        }
    }
}
