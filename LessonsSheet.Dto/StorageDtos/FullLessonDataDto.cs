using LessonsSheet.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Dto.StorageDtos
{
    public class FullLessonDataDto
    {
        public Guid SheetId { get; set; }
        public string Group { get; set; }
        public WeekDays WeekDayIndex { get; set; }
        public int OrderNumber { get; set; }
        public string Discipline { get; set; }
        public string Teacher { get; set; }
        public string Cabinet { get; set; }

        public string SecondDiscipline { get; set; }
        public string SecondTeacher { get; set; }
        public string SecondCabinet { get; set; }

        public List<ReplaceDto> ReplaceDtos { get; set; }
    }
}
