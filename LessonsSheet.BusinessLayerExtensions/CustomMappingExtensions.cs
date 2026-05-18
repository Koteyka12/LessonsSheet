using LessonsSheet.Dto;
using LessonsSheet.Entities;
using LessonsSheet.Entities.Main;
using System;

namespace LessonsSheet.BusinessLayerExtensions
{
    public static class CustomMappingExtensions
    {
        #region CustomMapping
        public static void MapToLessonDto(this EditLesson editLesson, LessonDto dto)
        {
            dto.Id = editLesson.Id;
            dto.WeekDayIndex = editLesson.WeekDayIndex;
            dto.OrderNumber = editLesson.OrderNumber;
            dto.Group = editLesson.Group.ShortName;
            dto.Discipline = editLesson.LessonData.Discipline?.Name;
            dto.Teacher = editLesson.LessonData.Teacher?.FullName;
            dto.Cabinet = editLesson.LessonData.Cabinet?.ShortName;
        }
        public static void MapToLessonDto(this EditReplace editReplace, LessonDto dto)
        {
            dto.Discipline = editReplace.LessonData.Discipline?.Name;
            dto.Teacher = editReplace.LessonData.Teacher?.FullName;
            dto.Cabinet = editReplace.LessonData.Cabinet?.ShortName;
            dto.IsReplaced = true;
        }
        public static void MapToLessonDto(this EditCloven editCloven, LessonDto dto)
        {
            dto.SecondDiscipline = editCloven.LessonData.Discipline?.Name;
            dto.SecondTeacher = editCloven.LessonData.Teacher?.FullName;
            dto.SecondCabinet = editCloven.LessonData.Cabinet?.ShortName;
            dto.IsClovened = true;
        }
        #endregion
    }
}
