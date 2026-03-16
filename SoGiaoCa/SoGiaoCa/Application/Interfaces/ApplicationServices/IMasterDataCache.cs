using SoGiaoCa.Application.DTOs.ChucDanhToChucCaNhanCache;
using SoGiaoCa.Application.DTOs.Organization;
using SoGiaoCa.Application.DTOs.Person;
using SoGiaoCa.Application.DTOs.TitleDto;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;
public interface IMasterDataCache
{
    bool IsCacheLoaded { get; }

    // Nạp dữ liệu vào RAM (Dùng token từ một User đại diện)
    Task InitializeAsync(string token);

    // Tìm kiếm nhanh trên RAM
    List<OrganizationTitlePerson> SearchPeople(string query, int limit = 20);

    // Lấy thông tin chi tiết của 1 nhân sự từ RAM
    OrganizationTitlePerson? GetPersonFromCache(int personId);
    // --- MỚI: Lấy danh sách danh mục riêng biệt ---
    List<OrganizationDto> GetOrganizations();
    List<TitleDto> GetTitles();
    // Làm mới dữ liệu (Xóa cache cũ để nạp lại)
    void ClearCache();
    IEnumerable<PersonDto> GetAllPeopleFromCache();

    List<OrganizationTitlePerson> AllPeople { get; }
}
