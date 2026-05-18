using System;

namespace LessonsSheet.Entities.Site
{
    public class SheetData : BaseEntity
    {
        public DateTime DateStart { get; set; }

        public DateTime DateEnd { get; set; }

        public bool IsEven { get; set; }

        public bool IsReplaced { get; set; }

        public DateTime ActualEditDate { get; set; }
    }
}
