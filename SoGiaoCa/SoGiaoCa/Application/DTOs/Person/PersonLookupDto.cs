namespace SoGiaoCa.Application.DTOs.Person;
// File: PersonLookupDto.cs
public class PersonLookupDto
{
    public int Id { get; set; }
    // Dùng tên chung là 'Ten' hoặc 'FullName' trong DTO
    public string Ten { get; set; } = string.Empty;
}