using SoGiaoCa.Application.DTOs.ChucDanhToChucCaNhanCache;
using SoGiaoCa.Application.DTOs.Person;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;


public interface IChamCongAnCaGiaoViecService
{
    /// <summary>
    /// Lấy danh sách cấu hình các Ca làm việc (Ca 1, Ca 2, Ca 3...)
    /// </summary>
    Task<List<CauHinhCa>> GetDanhSachCauHinhCaAsync();

    /// <summary>
    /// Lấy tên Ca hiện tại theo giờ hệ thống (Ví dụ: "Ca 1")
    /// </summary>
    Task<string> GetDanhSachCaHienTai();

    /// <summary>
    /// Lấy danh sách nhân sự thuộc kíp trực của Ca (Dựa trên Lịch Trực Mặc Định)
    /// </summary>
    /// <param name="caId">ID của Ca làm việc</param>
    Task<List<PersonDto>> GetDanhSachNhanSuCungKipAsync(int caId);

    /// <summary>
    /// Tìm kiếm nhân sự để làm bù/trực thay (Tìm trong Cache MasterData)
    /// </summary>
    /// <param name="keyword">Tên hoặc Mã nhân viên</param>
    /// <param name="donViId">ID Đơn vị (để ưu tiên tìm kiếm)</param>
    Task<List<PersonDto>> SearchNhanSuLamBuAsync(string keyword, int? donViId);
}