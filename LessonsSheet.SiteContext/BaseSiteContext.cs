using LessonsSheet.Entities.Site;
using LessonsSheet.SiteContext.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace LessonsSheet.SiteContext
{
    public class BaseSiteContext : DbContext, ISiteContext
    {
        protected string mConnectionString = null;

        protected BaseSiteContext(string connectionString)
        {
            mConnectionString = connectionString;
        }

        #region Entities
        public DbSet<SheetData> SheetDatas { get; set; }
        public DbSet<Lesson> Lessons { get; set; }

        public DbSet<Group> Groups { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        #endregion

        public void SaveChangesAndDetach()
        {
            SaveChanges();
            DetachAll();
        }

        public void DetachAll()
        {
            var entries = ChangeTracker.Entries().ToList();
            foreach (var entry in entries)
            {
                entry.State = EntityState.Detached;
            }
        }
    }
}
