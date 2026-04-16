namespace UserApplication.Models.Case
{
    public interface ICaseRepository
    {
        public Task<int> GetLastCaseIdAsync();
        public Task<IEnumerable<CaseModel>> Getall();
       
        public Task<IEnumerable<CaseModel>> GetAllById(int caseid);
        public Task<bool> AddCaseDetails(CaseModel login);
        public Task<bool> UpdateCaseDetails(int caseid, CaseModel login);
        public Task<bool> DeleteCaseDetails(int caseid);
    }
}
