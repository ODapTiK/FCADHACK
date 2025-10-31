namespace FCADHACK
{
    public class DataSource
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public bool IsActive { get; set; } 
    }
}
