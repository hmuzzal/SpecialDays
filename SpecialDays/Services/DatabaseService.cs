using SQLite;
using SpecialDays.Models;

namespace SpecialDays.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection _connection;

    public DatabaseService()
    {
    }

    private async Task InitAsync()
    {
        if (_connection is not null)
            return;

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "SpecialDays.db3");
        _connection = new SQLiteAsyncConnection(dbPath);
        await _connection.CreateTableAsync<SpecialDay>();
    }

    public async Task<List<SpecialDay>> GetDaysAsync()
    {
        await InitAsync();
        return await _connection.Table<SpecialDay>().ToListAsync();
    }

    public async Task<SpecialDay> GetDayAsync(int id)
    {
        await InitAsync();
        return await _connection.Table<SpecialDay>().Where(x => x.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveDayAsync(SpecialDay item)
    {
        await InitAsync();
        if (item.Id != 0)
            return await _connection.UpdateAsync(item);
        else
            return await _connection.InsertAsync(item);
    }

    public async Task<int> DeleteDayAsync(SpecialDay item)
    {
        await InitAsync();
        return await _connection.DeleteAsync(item);
    }
}
