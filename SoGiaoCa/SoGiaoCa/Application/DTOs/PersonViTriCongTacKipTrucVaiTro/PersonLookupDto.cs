namespace SoGiaoCa.Application.DTOs.PersonViTriCongTacKipTrucVaiTro;

public class PersonLookupDto
{
    public int Id { get; set; }
    public string Ten { get; set; } = string.Empty;
}

public class ViTriCongTacLookupDto
{
    public int Id { get; set; }
    public string TenViTri { get; set; } = string.Empty;
}

public class KipTrucLookupDto
{
    public int Id { get; set; }
    public string TenKip { get; set; } = string.Empty;
}