using Microsoft.EntityFrameworkCore;
using RailwayReservation.Api.Data;

public class SeatManagementService : ISeatManagementService
{
    private readonly RailwayDbContext _db;

    public SeatManagementService(RailwayDbContext db)
    {
        _db = db;
    }

    public async Task<bool> TryReserveSeatsAsync(int trainId, DateTime journeyDate, int seatCount)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();

        var train = await _db.Trains.FirstOrDefaultAsync(t => t.TrainId == trainId);
        if (train == null || train.AvailableSeats < seatCount)
            return false;

        train.AvailableSeats -= seatCount;

        var availability = await _db.CheckAvailabilities
            .FirstOrDefaultAsync(x => x.TrainId == trainId && x.JourneyDate == journeyDate);

        if (availability != null)
            availability.AvailableSeats -= seatCount;

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }

    public async Task ReleaseSeatsAsync(int trainId, DateTime journeyDate, int seatCount)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();

        var train = await _db.Trains.FirstAsync(t => t.TrainId == trainId);
        train.AvailableSeats += seatCount;

        var availability = await _db.CheckAvailabilities
            .FirstOrDefaultAsync(x => x.TrainId == trainId && x.JourneyDate == journeyDate);

        if (availability != null)
            availability.AvailableSeats += seatCount;

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
