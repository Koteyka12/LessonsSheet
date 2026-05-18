using LessonsSheet.Common.Enums;
using LessonsSheet.Dto;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LessonsSheet.Workers.Interfaces
{
    /// <summary>
    /// Класс, ответственный за бизнес-логику, узко связанную с контекстом конструктора расписания
    /// </summary>
    public interface IConstructorWorker
    {
        void CleanLesson(Guid lessonId);

        WeekDays GetLessonDay(Guid lessonId);

        ///// <summary>
        ///// Активированы ли замены для данной группы
        ///// </summary>
        //bool GetReplaceMode(string groupName);

        //void SetReplaceMode(string groupName, bool isEnabled);

        List<NotificationDto> CheckGroupData(string groupShortName);

        List<NotificationDto> CheckLessonCollisions(Guid lessonId, List<NotificationDto> notiList);

        // ---
        ObservableCollection<LessonDto> LoadDay(WeekDays weekDay, int lessonsPerDay, string groupShortName);

        void MergeLesson(Guid lessonId);

        /// <summary>
        /// Устанавливает одно из значений урока в базу данных
        /// </summary>
        /// <param name="data">Набор данных для установки значения</param>
        void SetValueInLesson(ValueChangingDto data);

        //void SetReplaceToLesson(ValueChangingDto data);

        void SplitLesson(Guid lessonId);

        void UpdateDay(ObservableCollection<LessonDto> dayCollection);

        void UpdateLesson(ObservableCollection<LessonDto> dayCollection, Guid lessonId);

        void UpdateLesson(LessonDto lessonDto);
        // ---
    }
}
