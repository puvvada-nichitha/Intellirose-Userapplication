namespace UserApplication.Models.Login
{
    public interface ILoginRepository
    {
        public Task<IEnumerable<LoginModel>> Getall();
        public  Task<IEnumerable<LoginModel>> GetAllByEmail(String email);
        public  Task<bool> AddLoginDetails(LoginModel login);
        public  Task<bool> UpdateLoginDetails(int active,string email);
        public  Task<bool> DeleteLoginDetails(string email);
    }
}
