using Task_Manger.Models;

namespace Task_Manger.DataProvider
{
    public interface IUserRepository
    {
        bool Login(string username, string password, out string mess);
        void CreateUser(User user, out bool res);
    }
}
