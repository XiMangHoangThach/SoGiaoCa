// Thay thế Namespace này bằng Namespace thực tế trong dự án của bạn
using SoGiaoCa.Application.DTOs;
using SoGiaoCa.Application.DTOs.CauHinhCa;
using System;
using System.Collections.Generic;
using System.Linq;

public static class ShiftHelper
{
    // Kho lưu trữ danh sách ca tạm thời trong bộ nhớ
    private static List<CauHinhCaViewModel> _listCa = new();

    /// <summary>
    /// Nạp dữ liệu ca từ Service vào Helper
    /// </summary>
    public static void SetData(List<CauHinhCaViewModel> data)
    {
        _listCa = data ?? new List<CauHinhCaViewModel>();
    }

    /// <summary>
    /// Lấy danh sách ca đang lưu trong Helper
    /// </summary>
    public static List<CauHinhCaViewModel> GetList()
    {
        return _listCa;
    }

    /// <summary>
    /// Xác định ca hiện tại dựa trên giờ hệ thống và cấu hình ca
    /// </summary>
    public static CauHinhCaViewModel? GetCurrent()
    {
        if (_listCa == null || !_listCa.Any()) return null;

        // Lấy giờ hiện tại của hệ thống
        TimeSpan now = DateTime.Now.TimeOfDay;

        return _listCa.FirstOrDefault(s => s.IsActive && (
            // Trường hợp 1: Ca trong ngày (Ví dụ: 06:00 - 14:00)
            (s.GioBatDau < s.GioKetThuc && now >= s.GioBatDau && now < s.GioKetThuc) ||

            // Trường hợp 2: Ca xuyên đêm (Ví dụ: 22:00 - 06:00)
            // Logic: Nếu giờ hiện tại >= 22:00 HOẶC giờ hiện tại < 06:00
            (s.GioBatDau > s.GioKetThuc && (now >= s.GioBatDau || now < s.GioKetThuc))
        ));
    }
}