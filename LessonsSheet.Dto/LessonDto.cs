using LessonsSheet.Common.Enums;
using System;

namespace LessonsSheet.Dto
{
    /// <summary>
    /// DTO урока
    /// </summary>
    public class LessonDto
    {
        /// <summary> ID урока </summary>
        public Guid Id { get; set; }

        /// <summary> День недели </summary>
        public WeekDays WeekDayIndex { get; set; }

        /// <summary> Порядковый номер урока </summary>
        public int OrderNumber { get; set; }

        /// <summary> Название дисциплины </summary>
        public string Group { get; set; }

        /// <summary> Название дисциплины </summary>
        public string Discipline { get; set; }

        /// <summary> Название дисциплины во второй части раздвоенной пары </summary>
        public string SecondDiscipline { get; set; }

        /// <summary> ФИО преподавателя </summary>
        public string Teacher { get; set; }

        /// <summary> ФИО преподавателя во второй части раздвоенной пары </summary>
        public string SecondTeacher { get; set; }

        /// <summary> Обозначение кабинета </summary>
        public string Cabinet { get; set; }

        /// <summary> Обозначение кабинета во второй части раздвоенной пары </summary>
        public string SecondCabinet { get; set; }

        /// <summary> Является ли раздвоенной </summary>
        public bool IsClovened { get; set; }

        /// <summary> Является ли замененной </summary>
        public bool IsReplaced { get; set; }
    }
}
