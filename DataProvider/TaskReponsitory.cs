using Task_Manger.Models;

namespace Task_Manger.DataProvider
{
    public class TaskReponsitory : ITaskReponsitory
    {
        public readonly QlCongViecContext _context;
        public TaskReponsitory(QlCongViecContext context)
        {
            _context = context;
        }
        public CongViec CreateTask(CongViec congViec, out bool res)
        {
            try
            {
                _context.CongViecs.Add(congViec);
                _context.SaveChanges();
                res =  true;
                return congViec;
            }
            catch (Exception ex)
            {
                res = false;
                throw new Exception(ex.Message);
            }
        }


        public void DeleteTask(int id, out bool res)
        {
            try
            {
                var task = _context.CongViecs.Find(id);
                if (task != null)
                {
                    _context.CongViecs.Remove(task);
                    _context.SaveChanges();
                    res = true;
                }
                else
                {
                    res = false;
                    throw new Exception("Task not found.");
                }
            }
            catch (Exception ex)
            {
                res = false;
                throw new Exception(ex.Message);
            }
        }

        public List<CongViec> GetAllTask(out bool res, string tenDangNhap)
        {
            try
            {
                List<CongViec> tasks = _context.CongViecs.Where(t => t.TenDangNhap == tenDangNhap).ToList();
                res = true;
                return tasks;
            }
            catch (Exception ex)
            {
                res = false;
                throw new Exception(ex.Message);
            }
        }

        public void UpdateTask(CongViec congViec, out bool res)
        {

            throw new NotImplementedException();
        }
    }
}
