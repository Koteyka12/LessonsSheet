using LessonsSheet.Context.SQLite;
using System;
using System.Collections.Generic;
using System.Text;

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
