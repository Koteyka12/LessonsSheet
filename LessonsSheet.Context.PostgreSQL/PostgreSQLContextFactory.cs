using LessonsSheet.Settings.Interfaces;
using LessonsSheet.Settings.KeysDicts;
using LessonsSheet.SiteContext.Interfaces;
using Microsoft.EntityFrameworkCore.Design;

namespace LessonsSheet.SiteContext.PostgreSQL
{
    public class PostgreSQLContextFactory : ISiteContextFactory, IDesignTimeDbContextFactory<PostgreSQLContext>
    {
        private readonly ISettingsManager mSettingsManager;
        private readonly string mConnectionString;
        protected ISiteContext mContext;

        public PostgreSQLContextFactory(ISettingsManager settingsManager)
        {
            mSettingsManager = settingsManager;

            mConnectionString = mSettingsManager.AppSettingsGet<string>(AppSettingsKeys.SiteDBConnectionString);
        }

        public PostgreSQLContext CreateDbContext(string[] args)
        {
            //var optionsBuilder = new DbContextOptionsBuilder<SQLiteContext>();
            //optionsBuilder.UseSqlite("Data Source=blog.db");

            return new PostgreSQLContext("");
        }

        public ISiteContext GetContext()
        {
            return mContext ??= new PostgreSQLContext(mConnectionString);
        }
    }
}
