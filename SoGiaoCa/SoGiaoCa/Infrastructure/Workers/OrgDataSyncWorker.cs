using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Services;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SoGiaoCa.Infrastructure.Workers
{
    public class OrgDataSyncWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _period = TimeSpan.FromHours(6); // Chạy mỗi 6 giờ

        public OrgDataSyncWorker(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Chờ một chút trước khi chạy lần đầu (tránh xung đột khi khởi động app)
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            using var timer = new PeriodicTimer(_period);
            while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var sharedService = scope.ServiceProvider.GetRequiredService<ISharedService>();

                    try
                    {
                        Console.WriteLine($"[{DateTime.Now}] Bắt đầu đồng bộ Full Sync ORG...");

                        // 1. ĐỒNG BỘ BẢNG CHA (Parents)

                      

                        Console.WriteLine($"[{DateTime.Now}] Đồng bộ Full Sync ORG hoàn tất.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[{DateTime.Now}] Lỗi đồng bộ ORG: {ex.Message}");
                    }
                }
            }
        }
    }
}