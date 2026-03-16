using HoangThach.AccountShared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using System.Security.Claims;

namespace SoGiaoCa.Components.Pages.Base;

public abstract class SgcManagerBase : ComponentBase,IDisposable
{
    [Inject] protected AuthenticationService authenticationService { get; set; } = default!;
    [Inject] protected IAuthService AuthService { get; set; } = default!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = default!;
    [Inject] protected ISnackbar Snackbar { get; set; } = default!;
    [Inject] protected IMasterDataCache MasterCache { get; set; } = default!;
    [CascadingParameter] protected Task<AuthenticationState>? authenticationState { get; set; }

    protected int UserId { get; set; } = 0;
    protected string? Gid { get; set; } = "";
    protected string? UserName { get; set; } = "";
    protected bool IsAuthenticated { get; set; } = false;
    protected bool _isLoading = true;
    protected int? _currentDonViId;
    protected CancellationTokenSource _cts = new CancellationTokenSource();
    protected int CurrentPersonId { get; set; } = 0; // Thêm biến nà
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            try
            {
                var token = await AuthService.CheckTokenAndRefresh(NavigationManager.BaseUri);
                if (!string.IsNullOrEmpty(token))
                {
                    await authenticationService.MarkUserAsAuthenticated(token, null);
                    var authState = await authenticationState!;
                    var user = authState.User;

                    if (user.Identity is not null && user.Identity.IsAuthenticated)
                    {
                        IsAuthenticated = true;

                        // Lấy UserId từ Claim (NameIdentifier là chuẩn nhất)
                        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                       ?? user.Claims.FirstOrDefault()?.Value;

                        if (int.TryParse(userIdClaim, out int parsedId))
                            UserId = parsedId;

                        Gid = user.FindFirst(c => c.Type == "Gid")?.Value;
                        UserName = user.FindFirst(c => c.Type == ClaimTypes.Name)?.Value;



                        // --- ĐOẠN SỬA ĐỔI QUAN TRỌNG CHO MASTER CACHE ---

                        // ⭐️ PHẢI GỌI DÒNG NÀY TRƯỚC KHI VÀO VÒNG LẶP WHILE
                        await MasterCache.InitializeAsync(token);
                        int retry = 0;
                        // Đợi đến khi IsCacheLoaded = true VÀ AllPeople không được null
                        while ((!MasterCache.IsCacheLoaded || MasterCache.AllPeople == null) && retry < 25)
                        {
                            await Task.Delay(300);
                            retry++;
                        }

                        if (MasterCache.AllPeople != null)
                        {
                            // So khớp UserId (đảm bảo so sánh cùng kiểu dữ liệu)
                            var person = MasterCache.AllPeople.FirstOrDefault(x => x.UserId == UserId);

                            if (person != null)
                            {
                                CurrentPersonId = person.PersonId;
                                _currentDonViId = person.OrganizationId;
                            }
                            else
                            {
                                // Log để debug nếu không tìm thấy sự liên kết
                                Console.WriteLine($"[SGC Warning] UserId {UserId} logged in but not linked to any Person in MasterCache.");
                            }
                        }
                        else
                        {
                            Snackbar.Add("Cảnh báo: Không thể tải dữ liệu nhân sự. Một số chức năng có thể không hoạt động.", Severity.Warning);
                        }
                        // ------------------------------------------------

                        // Gọi logic tải dữ liệu của trang con
                        await LoadData();
                    }
                    else NavigationManager.NavigateTo("/Logout");
                }
                else NavigationManager.NavigateTo("/Logout");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SgcManagerBase: {ex.Message}");
            }
            finally
            {
                _isLoading = false;
                StateHasChanged();
            }
        }
        Console.WriteLine($"[Debug UI] Cache loaded: {MasterCache.IsCacheLoaded}, Count: {MasterCache.AllPeople.Count}");
    }

    protected void ResetCancellationToken()
    {
        if (_cts.IsCancellationRequested || _cts == null)
        {
            _cts = new CancellationTokenSource();
        }
    }

    // Hàm abstract buộc các Manager con phải thực thi để lấy dữ liệu
    protected abstract Task LoadData();
    public void Dispose()
    {
        try
        {
            _cts.Cancel(); // Gửi tín hiệu hủy đến tất cả các Task đang chạy
            _cts.Dispose();
        }
        catch (ObjectDisposedException) { }
    }
}