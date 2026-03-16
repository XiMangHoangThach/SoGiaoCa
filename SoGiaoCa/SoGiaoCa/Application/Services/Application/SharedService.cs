using Azure.Core;
using Blazored.LocalStorage;
using HoangThach.AccountShared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Caching.Memory;
using SoGiaoCa.Application.DTOs.ChucDanhToChucCaNhanCache;
using SoGiaoCa.Application.DTOs.Common;
using SoGiaoCa.Application.DTOs.Organization;
using SoGiaoCa.Application.DTOs.Person;
using SoGiaoCa.Application.DTOs.TitleDto;
using SoGiaoCa.Application.DTOs.ToChuc;
using SoGiaoCa.Application.Interfaces.Services;
using SoGiaoCa.Domain.Entities;
using System.Data.SqlTypes;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SoGiaoCa.Application.Services.Application
{
    public class SharedService : ISharedService
    {
        [Inject] private IAuthService _authService { get; set; }
        [Inject] private IMemoryCache _cache { get; set; }
        [Inject] private NavigationManager _navigationManager { get; set; }

        private const string MasterCacheKey = "MASTER_DATA_PERSON_FLAT";


        public string accessToken = "";
        private readonly HttpClient _http;
        private readonly ILocalStorageService _localStorage;
        public SharedService(HttpClient http, IAuthService auth, IAuthService authService, NavigationManager navigationManager, IMemoryCache cache, ILocalStorageService localStorage)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://orgAPI.hoangthach.vn/"); // Thay đổi URL cơ sở nếu cần
            _authService = authService;
            _navigationManager = navigationManager;
            _cache = cache;
            _localStorage = localStorage;
        }

        private async Task AddBearerTokenAsync()
        {
            accessToken= await _authService.CheckTokenAndRefresh(_navigationManager.BaseUri);
           
        }

        public async Task<List<PersonDto?>> GetPersonAsync()
        {
            await AddBearerTokenAsync();
            if (string.IsNullOrEmpty(accessToken)) return null;

            var request = new HttpRequestMessage(HttpMethod.Get, $"api/Person");
     
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _http.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var userResponses = await response.Content.ReadFromJsonAsync<List<PersonDto>?>();
                return  userResponses?.ToList();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Lỗi: {response.StatusCode}, Nội dung: {error}");
                return null;
            }

        }
    
        public async Task<PersonDto?> GetPersonByIDAsync(int Id)
        {
            // Đảm bảo token được thêm
            await AddBearerTokenAsync();
            if (string.IsNullOrEmpty(accessToken)) return null;

            var request = new HttpRequestMessage(HttpMethod.Get, $"api/Person/{Id}");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _http.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
               
                try
                {
                    var userResponse = await response.Content.ReadFromJsonAsync<PersonDto?>();
                    return userResponse;
                }
                catch (Exception ex)
                {
                    // Trường hợp lỗi Deserialization sang Object đơn, có thể API SSO vẫn trả về List (dù tên hàm là GetByID)
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[Lỗi Deserialization] Thử đọc lại dưới dạng List. Nội dung: {error}. Lỗi gốc: {ex.Message}");

                    // Thử lại dưới dạng List<Person> để bao quát trường hợp API trả về List[1]
                    try
                    {
                        var userResponses = await response.Content.ReadFromJsonAsync<List<PersonDto>?>();
                        return userResponses?.FirstOrDefault();
                    }
                    catch (Exception innerEx)
                    {
                        Console.WriteLine($"[Lỗi Deserialization LẦN 2] Thất bại cả dạng Object và List: {innerEx.Message}");
                        return null;
                    }
                }
            }
            else
            {
                // Xử lý lỗi HTTP Status Code
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[Lỗi API SSO] Status: {response.StatusCode}, Nội dung: {error}");
                return null;
            }
        }

        /// <summary>
        /// Lấy danh sách tổ chức
        /// </summary>
        /// <returns></returns>
        public async Task<List<ToChucRutGon>?> LayToChuc()
        {
            // 1) Lấy trong cache trước
            //var cache = await _localStorage.GetItemAsync<List<TochucRutGon>>("cache_org_list");
            //if (cache != null && cache.Any())
            //    return cache;

            // 2) Không có cache -> gọi API
            await AddBearerTokenAsync().ConfigureAwait(false);
            if (string.IsNullOrEmpty(accessToken)) return null;

            var request = new HttpRequestMessage(HttpMethod.Get, $"api/Organization");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);


            var response = await _http.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var list = await response.Content.ReadFromJsonAsync<List<OrganizationDto>>();
                var rutgon = list?
                    .Select(x => new ToChucRutGon { Id = x.Id, Name = x.Name })
                    .ToList();

                // 3) Lưu vào cache
            //    await _localStorage.SetItemAsync("cache_org_list", rutgon);

                return rutgon;
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Lỗi: {response.StatusCode}, Nội dung: {error}");
                return null;
            }
        }

        /// <summary>
        /// Lấy danh sách tổ chức theo Id
        /// </summary>
        /// <returns></returns>
        public async Task<OrganizationDto?> LayToChucTheoId(int Id)
        {
            await AddBearerTokenAsync();
            if (string.IsNullOrEmpty(accessToken)) return null;

            var request = new HttpRequestMessage(HttpMethod.Get, $"api/Organization/{Id}");

            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _http.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var userResponses = await response.Content.ReadFromJsonAsync<List<OrganizationDto>?>();
                return userResponses?.FirstOrDefault();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Lỗi: {response.StatusCode}, Nội dung: {error}");
                return null;
            }

        }


        /// <summary>
        /// Lấy danh sách chức danh
        /// </summary>
        /// <returns></returns>
        public async Task<List<TitleDto>?> LayChucDanh()
        {
            await AddBearerTokenAsync();
            if (string.IsNullOrEmpty(accessToken)) return null;

            var request = new HttpRequestMessage(HttpMethod.Get, $"api/Title");

            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _http.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var userResponses = await response.Content.ReadFromJsonAsync<List<TitleDto>?>();
                return userResponses?.ToList();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Lỗi: {response.StatusCode}, Nội dung: {error}");
                return null;
            }

        }
        /// <summary>
        /// Lấy danh sách chức danh theo Id
        /// </summary>
        /// <returns></returns>
        public async Task<TitleDto?> LayChucDanhTheoId(int Id)
        {
            await AddBearerTokenAsync();
            if (string.IsNullOrEmpty(accessToken)) return null;

            var request = new HttpRequestMessage(HttpMethod.Get, $"api/Title/{Id}");

            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _http.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var userResponses = await response.Content.ReadFromJsonAsync<List<TitleDto>?>();
                return userResponses?.FirstOrDefault();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Lỗi: {response.StatusCode}, Nội dung: {error}");
                return null;
            }

        }


        /// <summary>
        /// Lấy danh sách tổ chức chức danh
        /// </summary>
        /// <returns></returns>
    


        public async Task<T?> GetAsync<T>(string url)
        {
            await AddBearerTokenAsync();
            return await _http.GetFromJsonAsync<T>(url);
        }

        public async Task<T?> PostAsync<T>(string url, object data)
        {
            await AddBearerTokenAsync();
            var res = await _http.PostAsJsonAsync(url, data);

            return await res.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T?> PutAsync<T>(string url, object data)
        {
            await AddBearerTokenAsync();
            var res = await _http.PutAsJsonAsync(url, data);

            return await res.Content.ReadFromJsonAsync<T>();
        }

        public async Task<bool> DeleteAsync(string url)
        {
            await AddBearerTokenAsync();
            var res = await _http.DeleteAsync(url);
            return res.IsSuccessStatusCode;
        }
    }
}
