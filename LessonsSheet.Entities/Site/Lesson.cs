using LessonsSheet.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace LessonsSheet.Entities.Site
{
    public class  Lesson : BaseEntity
    {
        [Required]
        public string Group { get; set; }

        [Required]
        public WeekDays WeekDayIndex { get; set; }

        [Required]
        public int OrderNumber { get; set; }

        public string Discipline { get; set; }

        public string Teacher { get; set; }

        public string Cabinet { get; set; }
    }
}
