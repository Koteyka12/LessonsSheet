using LessonsSheet.Context.Interfaces;
using LessonsSheet.Context.SQLite;
using System;

namespace LessonsSheet.Tests.SQLiteTestContext
{
    public class TestSQLiteContextFactory : SQLiteContextFactory
    {
        private const string cConnectionString = @"Data Source=C:\temp\LessonsSheet\TestLessonsSheet.db";

        public TestSQLiteContextFactory()
        {
        }

        public override IContext GetContext()
        {
            return mContext ??= new TestSQLiteContext(cConnectionString);
        }
    }
}
