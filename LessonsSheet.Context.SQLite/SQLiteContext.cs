using Microsoft.EntityFrameworkCore;

namespace LessonsSheet.Context.SQLite
{
    /// <summary>
    /// Manage connection to SQLite database
    /// </summary>
    public class SQLiteContext : BaseContext
    {
        public SQLiteContext(string connectionString) : base(connectionString)
        {
            //Database.EnsureCreated(); // not needed when migrations is used
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(mConnectionString);
        }
    }
}
