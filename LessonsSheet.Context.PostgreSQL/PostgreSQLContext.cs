using Microsoft.EntityFrameworkCore;
using System;

namespace LessonsSheet.SiteContext.PostgreSQL
{
    public class PostgreSQLContext : BaseSiteContext
    {
        public PostgreSQLContext(string connectionString) : base(connectionString)
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(mConnectionString);
        }
    }
}
