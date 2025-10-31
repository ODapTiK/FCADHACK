namespace FCADHACK
{
    public interface IDataEncryptor
    {
        public string GenerateEncryptedData(string data);
        public bool VerifyData(string encryptedData, string data);
    }
}
