using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task_Manger.DataProvider;
using Task_Manger.Models;

namespace Task_Manger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        public readonly IUserRepository user_Repo;
        public UserController(IUserRepository user_Repo)
        {
            this.user_Repo = user_Repo;
        }
        [HttpPost("Login")]
        public IActionResult Login([FromBody] User request)
        {
            string mess = string.Empty;
            bool res = user_Repo.Login(request.TenDangNhap, request.MatKhau, out mess);
            if (res)
            {
                return Ok(new { success = res, mess = mess });
            }
            return BadRequest(new { success = res, mess = mess });
        }
        [HttpPost]
        public IActionResult Create_Acc([FromBody] User user)
        {
            bool res = false;
            user_Repo.CreateUser(user, out res);
            if (res)
            {
                return Ok(new { success = res, mess = "Tạo tài khoản thành công" });
            }
            return BadRequest(new { success = res, mess = "Tạo tài khoản thất bại" });
        }
    }
}
