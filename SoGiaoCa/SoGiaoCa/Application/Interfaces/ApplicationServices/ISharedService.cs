using SoGiaoCa.Application.DTOs.ChucDanhToChucCaNhanCache;
using SoGiaoCa.Application.DTOs.Common;
using SoGiaoCa.Application.DTOs.Organization;
using SoGiaoCa.Application.DTOs.Person;
using SoGiaoCa.Application.DTOs.TitleDto;
using SoGiaoCa.Application.DTOs.ToChuc;
using SoGiaoCa.Application.DTOs.ViTriCongTac;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.Services
{
    public interface ISharedService
    {

     
        public Task<List<PersonDto?>> GetPersonAsync();
        public  Task<PersonDto?> GetPersonByIDAsync(int Id);
        public Task<List<ToChucRutGon>?> LayToChuc();
        public Task<OrganizationDto?> LayToChucTheoId(int Id);
        public  Task<List<TitleDto>?> LayChucDanh();
        public Task<TitleDto?> LayChucDanhTheoId(int Id);




        public Task<T?> GetAsync<T>(string url);
        public Task<T?> PostAsync<T>(string url, object data);
        public Task<bool> DeleteAsync(string url);
        public Task<T?> PutAsync<T>(string url, object data);
      //  public Task<List<LookupDto>> GetPersonLookupsAsync(List<int> personIds);


    }
}
