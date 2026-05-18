using LessonsSheet.Common.Enums;
using System;

namespace LessonsSheet.Dto
{
    public class ValueChangingDto
    {
        public Guid LessonId { get; set; }

        public string Value { get; set; }

        public ColumnDataTypes ColumnDataType { get; set; }
    }
}
