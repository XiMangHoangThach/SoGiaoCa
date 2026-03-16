namespace SoGiaoCa.Application.Interfaces.ApplicationServices;

public interface ILichTrucBulkService
{
    Task<int> GenerateLichTrucAutoAsync(int kipTrucId, int viTriId, DateTime tuNgay, DateTime denNgay, int userId, Guid sessionId);
}