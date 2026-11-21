using System.Collections.Generic;

namespace baitaplon.DAL
{
    /// <summary>
    /// Interface chung của tầng truy cập dữ liệu (OOP - Interface).
    /// Mọi DAL đơn giản đều phải hiện thực CRUD qua interface này.
    /// </summary>
    public interface IRepository<T> where T : class
    {
        List<T> GetAll();
        T GetById(int id);
        int Insert(T entity);
        bool Update(T entity);
        bool Delete(int id);
    }
}
