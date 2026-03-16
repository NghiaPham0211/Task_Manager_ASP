using Task_Manger.Models;

namespace Task_Manger.DataProvider
{
    public class UserRepository : IUserRepository
    {
        public readonly QlCongViecContext _context;
        public UserRepository(QlCongViecContext context)
        {
            _context = context;
        }
        public void CreateUser(User user, out bool res)
        {
            var newUser = new User
            {
                TenDangNhap = user.TenDangNhap,
                MatKhau = user.MatKhau,
            };
            try
            {
                _context.Users.Add(newUser);
                _context.SaveChanges();
                res = true;
            }
            catch (Exception ex)
            {
                res = false;
            }
        }

        public bool Login(string username, string password, out string mess)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.TenDangNhap == username && u.MatKhau == password);
                if (user == null)
                {
                    mess = "Sai tên đăng nhập hoặc mật khẩu";
                    return false;
                }

                mess = "Đăng nhập thành công";
                return true;
            }
            catch (Exception ex)
            {
                mess = "Đăng nhập thất bại! Kiểm tra lại dữ liệu ";
                return false;
            }
        }
    }
}
