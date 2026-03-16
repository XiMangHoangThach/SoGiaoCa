namespace SoGiaoCa.Application.Interfaces.ApplicationServices
{
    public interface ILichTrucGeneratorService
    {
        /// <summary>
        /// Sinh Lịch Trực Mặc Định cho một Kíp cụ thể theo Quy tắc luân phiên.
        /// </summary>
        Task GenerateScheduleByKipAsync(int kipTrucId, DateTime startDate, int durationDays, int? userId);

        /// <summary>
        /// Sinh Lịch Trực Mặc Định cho TẤT CẢ các Kíp đang Active.
        /// </summary>
        Task GenerateAllSchedulesAsync(DateTime startDate, int durationDays, int? userId);
    }
}
