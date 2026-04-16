namespace UserApplication.Models.Source
{
    public interface ISourceRepository
    {
        public  Task<IEnumerable<SourceModel>> GetAllAsync();
        public Task<SourceModel> GetByIdAsync(int sourceid);
        public Task<bool> AddSourceAsync(SourceModel source);
        public Task<bool> UpdateSourceAsync(int sourceid, SourceModel source);
        public  Task<bool> DeleteSourceAsync(int sourceid);

    }
}
