using Microsoft.Data.Sqlite;
namespace PastelcaseApp.Connection



{

    public class AppDbCon
    {
        private readonly string _dbPath;

        public AppDbCon(string dbPath)
        {
            _dbPath = dbPath;
        }
        public SqliteConnection GetConnection()
        {
            return new SqliteConnection($"Data Source={_dbPath}");
        }
    }
}

