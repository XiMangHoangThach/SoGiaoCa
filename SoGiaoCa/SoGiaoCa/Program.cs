using AutoMapper;
using Blazored.LocalStorage;
using HoangThach.AccountShared.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Application.Interfaces.Services;
using SoGiaoCa.Application.Mappers;
using SoGiaoCa.Application.Services.Application;
using SoGiaoCa.Application.Services.Repositories;
using SoGiaoCa.Components;
using SoGiaoCa.Infrastructure.Data;
using SoGiaoCa.Infrastructure.Repositories;
using SoGiaoCa.Infrastructure.Workers;
using System;
using static SoGiaoCa.Application.Interfaces.Services.ISharedService;


var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
// Add MudBlazor services
builder.Services.AddMudServices();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();



// ⭐️ Đăng ký Background Worker để chạy định kỳ
builder.Services.AddHostedService<OrgDataSyncWorker>();



#region SSO
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<AuthenticationStateProvider, HoangThach.AccountShared.Services.AuthenticationService>();
builder.Services.AddScoped<HoangThach.AccountShared.Services.AuthenticationService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddHttpClient();
#endregion
var connectionString = builder.Configuration.GetConnectionString("SGCDbContext");
//services.AddDbContext<SGCDbContext>(options =>
//    options.UseSqlServer(connectionString));
builder.Services.AddDbContextFactory<SGCDbContext>(options =>
    options.UseSqlServer(connectionString));




var orgAPI = builder.Configuration["ORGAPI"];

builder.Services.AddHttpClient<ISharedService, SharedService>(client =>
{
    client.BaseAddress = new Uri(orgAPI);
});

builder.Services.AddMemoryCache();

// ĐĂNG KÝ REPOSITORY
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ICauHinhCaRepository, CauHinhCaRepository>();
builder.Services.AddScoped<ILoaiCongRepository, LoaiCongRepository>();
builder.Services.AddScoped<IViTriCongTacRepository, ViTriCongTacRepository>();
builder.Services.AddScoped<IPersonViTriCongTacKipTrucVaiTroRepository, PersonViTriCongTacKipTrucVaiTroRepository>();
builder.Services.AddScoped<IVaiTroRepository, VaiTroRepository>();
builder.Services.AddScoped<ICapQuanLyRepository, CapQuanLyRepository>();
builder.Services.AddScoped<IKipTrucRepository, KipTrucRepository>();
builder.Services.AddScoped<ILichTrucMacDinhRepository, LichTrucMacDinhRepository>();
builder.Services.AddScoped<INhaAnCaRepository, NhaAnCaRepository>();
builder.Services.AddScoped<IViTriCongTacNhaAnCaRepository, ViTriCongTacNhaAnCaRepository>();
builder.Services.AddScoped<ICongViecChuanHoaRepository, CongViecChuanHoaRepository>();
builder.Services.AddScoped<ILichTrucThucTeRepository, LichTrucThucTeRepository>();
builder.Services.AddScoped<ILichTrucThucTeRepository, LichTrucThucTeRepository>();
builder.Services.AddScoped<IQuyTacXoayCaRepository, QuyTacXoayCaRepository>();
builder.Services.AddScoped<IChamCongAnCaGiaoViecRepository, ChamCongAnCaGiaoViecRepository>();
builder.Services.AddScoped<IGiaoCaRepository, GiaoCaRepository>();
builder.Services.AddScoped<IVatTuDocHaiRepository, VatTuDocHaiRepository>();
builder.Services.AddScoped<IDinhMucDocHaiNhanSuRepository, DinhMucDocHaiNhanSuRepository>();



// ĐĂNG KÝ SERVICE
builder.Services.AddScoped<ICauHinhCaService, CauHinhCaService>();
builder.Services.AddScoped<ILoaiCongService, LoaiCongService>();
builder.Services.AddScoped<IViTriCongTacService, ViTriCongTacService>();
builder.Services.AddScoped<IPersonViTriCongTacKipTrucVaiTroService, PersonViTriCongTacKipTrucVaiTroService>();
builder.Services.AddScoped<IVaiTroService, VaiTroService>(); 
builder.Services.AddScoped<ICapQuanLyService, CapQuanLyService>(); 
builder.Services.AddScoped<IQuyTacXoayCaService, QuyTacXoayCaService>(); 
builder.Services.AddScoped<IKipTrucService, KipTrucService>(); 
builder.Services.AddScoped<ILichTrucMacDinhService, LichTrucMacDinhService>();
builder.Services.AddScoped<INhaAnCaService, NhaAnCaService>();
builder.Services.AddScoped<IViTriCongTacNhaAnCaAppService, ViTriCongTacNhaAnCaAppService>();
builder.Services.AddScoped<ICongViecChuanHoaService, CongViecChuanHoaService>();
builder.Services.AddScoped<IChamCongAnCaGiaoViecService, ChamCongAnCaGiaoViecService>();
builder.Services.AddScoped<IVatTuDocHaiService, VatTuDocHaiService>();
builder.Services.AddScoped<IDinhMucDocHaiNhanSuService, DinhMucDocHaiNhanSuService>();
builder.Services.AddScoped<ILinhDocHaiService, LinhDocHaiService>();




// Đăng ký Singleton để dùng chung cho mọi User/Trang
builder.Services.AddSingleton<IMasterDataCache, MasterDataCache>();
builder.Services.AddHostedService<MasterDataRefreshWorker>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IGiaoCaService, GiaoCaService>();
// --- SỬA ĐỔI CẤU HÌNH AUTO MAPPER ---


var applicationAssembly = typeof(MappingProfile).Assembly;

// 1. Đăng ký Configuration Expression: 
// Định nghĩa cấu hình ánh xạ của bạn
var configExpression = new MapperConfigurationExpression();
configExpression.AddProfile(new MappingProfile()); // Thêm Profile vào Expression

// 2. Đăng ký MapperConfiguration (IConfigurationProvider)
// Phải dùng AddSingleton với lambda để có thể gọi provider
builder.Services.AddSingleton<MapperConfiguration>(provider =>
{
    // Lấy ILoggerFactory từ DI (bắt buộc theo hàm tạo của bạn)
    var loggerFactory = provider.GetRequiredService<ILoggerFactory>();

    // Khởi tạo MapperConfiguration với cả hai tham số
    return new MapperConfiguration(configExpression, loggerFactory);
});

// 3. Đăng ký IMapper
// Lấy MapperConfiguration đã đăng ký và tạo IMapper
builder.Services.AddSingleton<IMapper>(provider =>
    provider.GetRequiredService<MapperConfiguration>().CreateMapper(provider.GetService)); // Dùng CreateMapper(provider.GetService)

// --- Kết thúc cấu hình AutoMapper ---

var app = builder.Build();



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthorization();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
