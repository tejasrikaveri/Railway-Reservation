public interface ISeatManagementService
{
    Task<bool> TryReserveSeatsAsync(int trainId, DateTime journeyDate, int seatCount);
    Task ReleaseSeatsAsync(int trainId, DateTime journeyDate, int seatCount);
}
