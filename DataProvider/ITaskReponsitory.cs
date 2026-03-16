using Task_Manger.Models;

namespace Task_Manger.DataProvider
{
    public interface ITaskReponsitory
    {
        List<CongViec> GetAllTask(out bool res, string tenDangNhap);
        CongViec CreateTask(CongViec congViec, out bool res);
        void UpdateTask(CongViec congViec, out bool res);
        void DeleteTask(int id, out bool res);
    }
}
