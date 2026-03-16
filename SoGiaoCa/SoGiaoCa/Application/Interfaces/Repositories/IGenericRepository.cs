namespace SoGiaoCa.Application.Interfaces.Repositories
{
    // Định nghĩa Generic Repository Interface
    // T: là kiểu Entity (ví dụ: LoaiCong, CauHinhCa)
    public interface IGenericRepository<T> where T : class
    {
        // CRUD CƠ BẢN

        /// <summary>
        /// Lấy một Entity theo Id.
        /// </summary>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Lấy tất cả các Entity.
        /// </summary>
        Task<List<T>> GetAllAsync();

        /// <summary>
        /// Thêm một Entity mới vào Database.
        /// </summary>
        Task AddAsync(T entity);

        /// <summary>
        /// Cập nhật một Entity đã tồn tại.
        /// </summary>
        Task UpdateAsync(T entity);

        /// <summary>
        /// Xóa vĩnh viễn (Hard Delete) một Entity.
        /// </summary>
        Task DeleteAsync(T entity);

        // THAO TÁC KHÁC
        // ⭐️ BỔ SUNG: Khai báo hàm thêm nhiều bản ghi
        Task AddRangeAsync(IEnumerable<T> entities);
        /// <summary>
        /// Phương thức kết hợp: Thêm (nếu Id=0) hoặc Cập nhật (nếu Id > 0).
        /// </summary>
        Task SaveAsync(T entity);

        // Bạn có thể thêm các truy vấn lọc khác tại đây nếu cần thiết
        // Task<List<T>> GetWhere(Expression<Func<T, bool>> predicate);
    }
}
