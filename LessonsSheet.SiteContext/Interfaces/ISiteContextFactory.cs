using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.SiteContext.Interfaces
{
    public interface ISiteContextFactory
    {
        /// <summary>
        /// Returns database context
        /// </summary>
        ISiteContext GetContext();
    }
}
