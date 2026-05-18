using LessonsSheet.Context.Interfaces;
using Microsoft.EntityFrameworkCore.Design;

namespace LessonsSheet.Context.SQLite
{
    /// <summary>
    /// Allows to get SQLite context of database
    /// </summary>
    public class SQLiteContextFactory : IContextFactory, IDesignTimeDbContextFactory<SQLiteContext>
    {
        private const string cConnectionString = "Filename=LessonsSheet.db";
        protected IContext mContext;

        public SQLiteContextFactory()
        {
        }

        /// <summary>
        /// Returns SQLite database context
        /// </summary>
        public virtual IContext GetContext()
        {
            return mContext ??= new SQLiteContext(cConnectionString);
        }

        public SQLiteContext CreateDbContext(string[] args)
        {
            //var optionsBuilder = new DbContextOptionsBuilder<SQLiteContext>();
            //optionsBuilder.UseSqlite("Data Source=blog.db");

            return new SQLiteContext(cConnectionString);
        }
    }
}
