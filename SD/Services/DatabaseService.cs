using SQLite;
using SD.Models;

namespace SD.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database != null)
            return _database;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "shaadi.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<Booking>();
        return _database;
    }

    public async Task<int> SaveBookingAsync(Booking booking)
    {
        var db = await GetDatabaseAsync();
        return await db.InsertAsync(booking);
    }

    public async Task<List<Booking>> GetBookingsAsync()
    {
        var db = await GetDatabaseAsync();
        return await db.Table<Booking>().OrderByDescending(b => b.Id).ToListAsync();
    }

    public async Task<int> DeleteBookingAsync(Booking booking)
    {
        var db = await GetDatabaseAsync();
        return await db.DeleteAsync(booking);
    }
}