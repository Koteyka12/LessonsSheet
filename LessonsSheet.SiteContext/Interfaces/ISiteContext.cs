using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.SiteContext.Interfaces
{
    public interface ISiteContext
    {
        DbSet<T> Set<T>() where T : class;

        int SaveChanges();

        void SaveChangesAndDetach();
    }
}
