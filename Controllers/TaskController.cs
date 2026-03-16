using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task_Manger.DataProvider;
using Task_Manger.Models;

namespace Task_Manger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        public readonly ITaskReponsitory task_Repo;
        public TaskController(ITaskReponsitory task_Repo)
        {
            this.task_Repo = task_Repo;
        }
        [HttpGet]
        public IActionResult getAllTask([FromQuery] string tenDangNhap)
        {
            bool res = false;
            List<CongViec> listTask = task_Repo.GetAllTask(out res, tenDangNhap);
            if (res)
            {
                return Ok(new { success = res, body = listTask });
            }
            return BadRequest(new
            {
                success = res,
                mess = "Get all task failed"
            });
        }
        [HttpPost]
        public IActionResult createTask([FromBody] CongViec cv)
        {
            bool res = false;
            var task = task_Repo.CreateTask(cv, out res);
            if (res)
            {
                return Ok(new { success = res, body = task });
            }
            return BadRequest(new
            {
                success = res,
                mess = "Create task failed"
            });
        }
        [HttpDelete("{id}")]
        public IActionResult deleteTask(int id)
        {
            bool res = false;
            task_Repo.DeleteTask(id, out res);
            if (res)
            {
                return Ok(new { success = res, mess = "Delete task successfully" });
            }
            return BadRequest(new
            {
                success = res,
                mess = "Delete task failed"
            });
        }
    }
}
