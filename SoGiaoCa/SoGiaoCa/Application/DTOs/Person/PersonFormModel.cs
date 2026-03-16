namespace SoGiaoCa.Application.DTOs.Person;
// File: PersonFormModel.cs
using System.ComponentModel.DataAnnotations;

public class PersonFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên")]
    [StringLength(10, ErrorMessage = "Tên không được quá 10 ký tự.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ")]
    [StringLength(50, ErrorMessage = "Họ không được quá 50 ký tự.")]
    public string FamilyName { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    [StringLength(20, ErrorMessage = "Số CMND/CCCD không được quá 20 ký tự.")]
    public string IdNumber { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Email không được quá 100 ký tự.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Số điện thoại không được quá 20 ký tự.")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    public string PhoneNumber { get; set; } = string.Empty;

    // Giả định Sex là enum/int
    [Required(ErrorMessage = "Vui lòng chọn giới tính")]
    public int Sex { get; set; } // Dùng int cho DTO

    public int? BirthPlaceId { get; set; } // FK

    // Kế thừa từ BaseEntity
    public string? Description { get; set; }
    public int UserId { get; set; } // ModifiedBy/CreatedBy
    public Guid SessionId { get; set; }
}