using LessonsSheet.Context.SQLite;
using Microsoft.EntityFrameworkCore;

namespace LessonsSheet.Tests.SQLiteTestContext
{
    public class TestSQLiteContext : SQLiteContext
    {
        public TestSQLiteContext(string connectionString) : base(connectionString)
        {
            Database.EnsureCreated();
        }
    }
}
