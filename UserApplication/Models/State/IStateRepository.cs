namespace UserApplication.Models.State
{
    public interface IStateRepository
    {
        public Task<IEnumerable<StateModel>> GetAllAsync();
    }
}
