using SoGiaoCa.Application.DTOs.ChucDanhToChucCaNhanCache;
using SoGiaoCa.Application.DTOs.Organization;
using SoGiaoCa.Application.DTOs.Person;
using SoGiaoCa.Application.DTOs.TitleDto;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace SoGiaoCa.Application.Services.Application;

public class MasterDataCache : IMasterDataCache
{
    private List<OrganizationTitlePerson> _cachePeople = new();
    private List<OrganizationDto> _cacheOrgs = new();
    private List<TitleDto> _cacheTitles = new();

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
    private const string BaseUrl = "https://orgapi.hoangthach.vn/";

    public MasterDataCache(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public bool IsCacheLoaded => _cachePeople.Any() && _cacheOrgs.Any();

    public List<OrganizationTitlePerson> AllPeople => _cachePeople;

    public async Task InitializeAsync(string token)
    {
        if (IsCacheLoaded) return;

        await _lock.WaitAsync();
        try
        {
            if (IsCacheLoaded) return;

            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(BaseUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Console.WriteLine("[MasterCache] Đang gọi các API nạp dữ liệu...");

            var taskPeopleRel = client.GetAsync("api/OrganizationTitlePerson");
            var taskOrgs = client.GetAsync("api/Organization");
            var taskTitles = client.GetAsync("api/Title");

            await Task.WhenAll(taskPeopleRel, taskOrgs, taskTitles);

            // 1. Xử lý Orgs & Titles (Giữ nguyên logic của bạn nhưng thêm log)
            var resOrgs = await taskOrgs;
            if (resOrgs.IsSuccessStatusCode)
                _cacheOrgs = await resOrgs.Content.ReadFromJsonAsync<List<OrganizationDto>>() ?? new();

            var resTitles = await taskTitles;
            if (resTitles.IsSuccessStatusCode)
                _cacheTitles = await resTitles.Content.ReadFromJsonAsync<List<TitleDto>>() ?? new();

            // 2. Xử lý Nhân sự quan hệ (Phần quan trọng nhất)
            var resPeople = await taskPeopleRel;
            if (resPeople.IsSuccessStatusCode)
            {
                var rawData = await resPeople.Content.ReadFromJsonAsync<List<JsonElement>>();
                if (rawData != null)
                {
                    var tempPeople = new List<OrganizationTitlePerson>();
                    foreach (var item in rawData)
                    {
                        try
                        {
                            // Kiểm tra ID bản ghi chính
                            int relId = item.TryGetProperty("id", out var idProp) ? idProp.GetInt32() : 0;
                            int personId = item.TryGetProperty("personId", out var pIdProp) ? pIdProp.GetInt32() : 0;
                            int userId = 0;

                            // Bóc tách Person
                            string fullName = "N/A", email = "", phone = "";
                            if (item.TryGetProperty("person", out var pObj) && pObj.ValueKind != JsonValueKind.Null)
                            {
                                fullName = pObj.TryGetProperty("fullName", out var fn) ? fn.GetString() ?? "N/A" : "N/A";
                                email = pObj.TryGetProperty("email", out var em) ? em.GetString() ?? "" : "";
                                phone = pObj.TryGetProperty("phoneNumber", out var ph) ? ph.GetString() ?? "" : "";

                                // ⭐️ KIỂM TRA USERID (Có thể là chuỗi hoặc số tùy API)
                                if (pObj.TryGetProperty("userId", out var Uid))
                                {
                                    if (Uid.ValueKind == JsonValueKind.Number) userId = Uid.GetInt32();
                                    else if (Uid.ValueKind == JsonValueKind.String && int.TryParse(Uid.GetString(), out var u)) userId = u;
                                }
                            }

                            // Bóc tách OrgTitle
                            int orgTitleId = 0, orgId = 0, titleId = 0;
                            string orgName = "N/A", titleName = "N/A";

                            if (item.TryGetProperty("organizationTitle", out var otObj) && otObj.ValueKind != JsonValueKind.Null)
                            {
                                orgTitleId = otObj.TryGetProperty("id", out var otId) ? otId.GetInt32() : 0;

                                if (otObj.TryGetProperty("organization", out var oObj) && oObj.ValueKind != JsonValueKind.Null)
                                {
                                    orgId = oObj.TryGetProperty("id", out var oId) ? oId.GetInt32() : 0;
                                    orgName = oObj.TryGetProperty("name", out var oName) ? oName.GetString() ?? "N/A" : "N/A";
                                }

                                if (otObj.TryGetProperty("title", out var tObj) && tObj.ValueKind != JsonValueKind.Null)
                                {
                                    titleId = tObj.TryGetProperty("id", out var tId) ? tId.GetInt32() : 0;
                                    titleName = tObj.TryGetProperty("name", out var tName) ? tName.GetString() ?? "N/A" : "N/A";
                                }
                            }

                            tempPeople.Add(new OrganizationTitlePerson
                            {
                                Id = relId,
                                PersonId = personId,
                                OrganizationTitleId = orgTitleId,
                                OrganizationId = orgId,
                                TitleId = titleId,
                                FullName = fullName,
                                Email = email,
                                PhoneNumber = phone,
                                OrganizationName = orgName,
                                TitleName = titleName,
                                UserId = userId,
                                SearchContent = ConvertToUnsign($"{fullName} {orgName} {titleName}").ToLower()
                            });
                        }
                        catch (Exception ex)
                        {
                            // Log lỗi cụ thể của từng bản ghi để debug
                            Console.WriteLine($"[MasterCache Error] Bóc tách record lỗi: {ex.Message}");
                            continue;
                        }
                    }
                    _cachePeople = tempPeople;
                    Console.WriteLine($"[MasterCache] Nạp xong! People: {_cachePeople.Count}, Orgs: {_cacheOrgs.Count}");
                }
            }
            else
            {
                Console.WriteLine($"[MasterCache Error] API People trả về lỗi: {resPeople.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[MasterCache Error] Lỗi InitializeAsync: {ex.Message}");
        }
        finally
        {
            _lock.Release();
        }
    }



    // --- Các phương thức truy xuất dữ liệu từ RAM ---

    public List<OrganizationTitlePerson> SearchPeople(string query, int limit = 20)
    {
        if (string.IsNullOrWhiteSpace(query)) return _cachePeople.Take(limit).ToList();
        var searchToken = ConvertToUnsign(query).ToLower();
        return _cachePeople.Where(x => x.SearchContent.Contains(searchToken)).Take(limit).ToList();
    }

    public OrganizationTitlePerson? GetPersonFromCache(int personId)
        => _cachePeople.FirstOrDefault(x => x.PersonId == personId);

    public List<OrganizationDto> GetOrganizations() => _cacheOrgs.OrderBy(x => x.Name).ToList();

    public List<TitleDto> GetTitles() => _cacheTitles.OrderBy(x => x.Name).ToList();

    public void ClearCache()
    {
        _cachePeople.Clear();
        _cacheOrgs.Clear();
        _cacheTitles.Clear();
    }

    private string ConvertToUnsign(string str)
    {
        if (string.IsNullOrEmpty(str)) return "";
        str = str.Normalize(NormalizationForm.FormD);
        StringBuilder sb = new StringBuilder();
        foreach (char c in str)
        {
            if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D');
    }


    public IEnumerable<PersonDto> GetAllPeopleFromCache()
    {
        // Giả sử bạn lưu nhân sự trong một Dictionary<_allPersons> hoặc biến tương tự
        // Trả về toàn bộ Value của Dictionary đó
        if (_cachePeople == null) return Enumerable.Empty<PersonDto>();

        return _cachePeople.Select(x => new PersonDto
        {
            Id = x.PersonId,
            FullName = x.FullName,
            OrganizationId = x.OrganizationId,
            OrganizationName = x.OrganizationName
            // Thêm các trường khác nếu PersonDto có
        }).ToList();
    }
}

