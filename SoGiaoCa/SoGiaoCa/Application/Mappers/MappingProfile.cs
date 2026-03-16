using AutoMapper;
using SoGiaoCa.Application.DTOs.CauHinhCa;
using SoGiaoCa.Application.DTOs.CongViecChuanHoa;
using SoGiaoCa.Application.DTOs.KipTruc;
using SoGiaoCa.Application.DTOs.LoaiCong;
using SoGiaoCa.Application.DTOs.NhaAnCa;
using SoGiaoCa.Application.DTOs.PersonViTriCongTacKipTrucVaiTro;
using SoGiaoCa.Application.DTOs.QuyTacXoayCa;
using SoGiaoCa.Application.DTOs.ViTriCongTac; // DTO/ViewModel
using SoGiaoCa.Application.DTOs.ViTriCongTac_NhaAnCa;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Components.Pages.File_khong_dung;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Domain.Enums; // Entity gốc

namespace SoGiaoCa.Application.Mappers;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Map từ Entity sang ViewModel
        CreateMap<ViTriCongTac, ViTriCongTacViewModel>()
            .ForMember(dest => dest.TenToChuc, opt => opt.Ignore()) // Tạm thời bỏ qua để xử lý sau
               .AfterMap<EnrichViTriCongTacAction>();

        // Map từ FormModel sang Entity
        CreateMap<ViTriCongTacFormModel, ViTriCongTac>().ReverseMap();
        // Ánh xạ từ DTO/FormModel sang Domain Entity
        CreateMap<CauHinhCaFormModel, CauHinhCa>()
            // 1. Ánh xạ trực tiếp IsActive (nếu cùng tên và cùng kiểu)
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))

            // 2. ⭐️ BẮT BUỘC: Thiết lập giá trị cho trường Status trong Entity
            // Nếu đây là form cập nhật/thêm mới (chưa phải xóa mềm), Status luôn là 1 (Bình thường).
            // AutoMapper cần biết gán gì cho trường Status này.
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (short)1));

        // (Không cần .ReverseMap() ở đây vì việc ánh xạ Status ngược lại phức tạp hơn)

        // Ánh xạ từ Domain Entity sang DTO/FormModel (để Load dữ liệu/Edit)
        CreateMap<CauHinhCa, CauHinhCaViewModel>()
        // Bạn cần ánh xạ các trường cần thiết. 
        // Đặc biệt là trường IsActive và KhoangThoiGian (tạo từ GioBatDau/GioKetThuc).
        .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
        .ForMember(dest => dest.KhoangThoiGian, opt => opt.MapFrom(src =>
            $"{src.GioBatDau.ToString(@"hh\:mm")} - {src.GioKetThuc.ToString(@"hh\:mm")}"))

        // Xử lý trường TrangThaiText (ví dụ: đang hoạt động/ngừng hoạt động)
        .ForMember(dest => dest.TrangThaiText, opt => opt.MapFrom(src => src.IsActive ? "Đang hoạt động" : "Ngừng hoạt động"));

        CreateMap<CauHinhCa, CauHinhCaFormModel>()
        // Đảm bảo GioBatDau và GioKetThuc được ánh xạ sang kiểu Nullable an toàn
        .ForMember(dest => dest.GioBatDau, opt => opt.MapFrom(src => (TimeSpan?)src.GioBatDau))
        .ForMember(dest => dest.GioKetThuc, opt => opt.MapFrom(src => (TimeSpan?)src.GioKetThuc))
        .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
        // Bỏ qua các trường chỉ dùng để lưu trong FormModel
        .ForMember(dest => dest.UserId, opt => opt.Ignore())
        .ForMember(dest => dest.SessionId, opt => opt.Ignore());
        // ⭐️ CẤU HÌNH ÁNH XẠ CHO LOAICONG FORM MODEL (Đã có) ⭐️
        // Dùng cho Load/Save dữ liệu form
        CreateMap<LoaiCong, LoaiCongFormModel>().ReverseMap();

        // ⭐️ CẤU HÌNH ÁNH XẠ CHO LOAICONG VIEW MODEL (Mới thêm) ⭐️
        // Dùng cho Load danh sách (GetAll)
        CreateMap<LoaiCong, LoaiCongViewModel>().ReverseMap();

        // 1. Cấu hình ánh xạ cho Entity cha (QuyTacXoayCa)
        CreateMap<QuyTacXoayCaFormModel, QuyTacXoayCa>()
            .ReverseMap(); // Ánh xạ cả hai chiều (từ Entity -> DTO và ngược lại)

        // 2. Cấu hình ánh xạ cho Entity con (BuocXoayCa)
        // Lưu ý: Bạn cần có DTO tương ứng cho BuocXoayCa, giả sử là BuocXoayCaFormModel
        CreateMap<BuocXoayCaFormModel, BuocXoayCa>()
            .ReverseMap();

        // Mapping cho Kíp Trực (CRUD)
        CreateMap<KipTruc, KipTrucViewModel>().ReverseMap();
        CreateMap<KipTruc, KipTrucFormModel>().ReverseMap();


        // Ánh xạ cho thực thể Nhà Ăn Ca
        CreateMap<NhaAnCa, NhaAnCaViewModel>();
        CreateMap<NhaAnCa, NhaAnCaFormModel>().ReverseMap();
        // Ánh xạ cho thực thể Vị Trí Công Tác - Nhà Ăn Ca
        CreateMap<ViTriCongTacNhaAnCa, ViTriCongTacNhaAnCaViewModel>()
            .ForMember(dest => dest.TenViTri, opt => opt.MapFrom(src => src.ViTriCongTac.TenViTri))
            .ForMember(dest => dest.TenNhaAn, opt => opt.MapFrom(src => src.NhaAnCa.Ten))
            .ForMember(dest => dest.LoaiHinh, opt => opt.MapFrom(src => src.Status)); // Sử dụng Status làm Loại hình ăn

        CreateMap<ViTriCongTacNhaAnCa, ViTriCongTacNhaAnCaFormModel>()
            .ForMember(dest => dest.LoaiHinh, opt => opt.MapFrom(src => src.Status))
            .ReverseMap()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.LoaiHinh))
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore());



        // 3. Mapping cho bảng trung gian (Nếu cần dùng ở chỗ khác)
        CreateMap<CongViecChuanHoaViTriCongTac, CongViecChuanHoaViewModel>()
            .ForMember(dest => dest.NoiDung, opt => opt.MapFrom(src => src.NoiDung))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CongViecId));

        CreateMap<PersonViTriCongTacKipTrucVaiTro, PersonViTriCongTacKipTrucVaiTroViewModel>().ReverseMap();

        // Đừng quên Map cho FormModel nếu cần
        CreateMap<PersonViTriCongTacKipTrucVaiTro, PersonViTriCongTacKipTrucVaiTroFormModel>().ReverseMap();
    }
    // Logic bổ trợ để lấy tên từ Cache ngay trong quá trình Map
    public class EnrichViTriCongTacAction : IMappingAction<ViTriCongTac, ViTriCongTacViewModel>
    {
        private readonly IMasterDataCache _masterCache;
        public EnrichViTriCongTacAction(IMasterDataCache masterCache)
        {
            _masterCache = masterCache;
        }

        public void Process(ViTriCongTac source, ViTriCongTacViewModel destination, ResolutionContext context)
        {
            var orgs = _masterCache.GetOrganizations();
            destination.TenToChuc = orgs.FirstOrDefault(o => o.Id == source.ToChucId)?.Name ?? "N/A";
        }
    }
}
