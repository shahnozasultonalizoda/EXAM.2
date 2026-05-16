using Npgsql;

namespace Infrastructure.Interfaces.Data;

public class DataContext
{
    const string connectionstring = "Server=localhost;Database=WorkSpace;Username=postgres;Password=america2025";
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionstring);
    } 
}
