using SoGiaoCa.Application.Interfaces.ApplicationServices;

namespace SoGiaoCa.Application.Services.Application;

public class MasterDataRefreshWorker : BackgroundService
{
    private readonly IMasterDataCache _cache;
    private readonly IServiceProvider _serviceProvider;

    public MasterDataRefreshWorker(IMasterDataCache cache, IServiceProvider serviceProvider)
    {
        _cache = cache;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Cập nhật định kỳ mỗi 4 tiếng
            await Task.Delay(TimeSpan.FromHours(4), stoppingToken);

            // Cần lấy token mới hoặc dùng token hệ thống để refresh
            // await _cache.InitializeAsync(systemToken);
        }
    }
}