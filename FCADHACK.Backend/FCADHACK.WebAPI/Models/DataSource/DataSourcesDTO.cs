namespace FCADHACK
{
    public class DataSourcesDTO
    {
        public List<DataSourceDTO> Added { get; set; } = [];
        public List<DataSourceDTO> Changed { get; set; } = [];
        public List<string> Deleted { get; set; } = [];
    }
}
