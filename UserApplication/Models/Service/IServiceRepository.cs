namespace UserApplication.Models.Service
{
    public interface IServiceRepository
    {
        public Task<IEnumerable<ServiceModel>> GetAllAsync();
        public Task<ServiceModel> GetByIdAsync(int serviceid);
        public Task<bool> AddServiceAsync(ServiceModel service);
        public Task<bool> UpdateServiceAsync(int serviceid, ServiceModel service);
        public Task<bool> DeleteServiceAsync(int serviceid);
    }
}
