using LessonsSheet.Common.Enums;
using LessonsSheet.Common.Errors;
using LessonsSheet.Common.Extensions;
using LessonsSheet.Context.Interfaces;
using LessonsSheet.Dto;
using LessonsSheet.Entities;
using LessonsSheet.Entities.Main;
using LessonsSheet.Workers.Base;
using LessonsSheet.Workers.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LessonsSheet.Workers
{
    /// <inheritdoc cref="IConstructorWorker"/>
    public class ConstructorWorker : ContextWorker, IConstructorWorker
    {
        public ConstructorWorker(IContextFactory contextFactory)
            : base (contextFactory)
        { }

        public WeekDays GetLessonDay(Guid lessonId)
        {
            var lesson = Context.Set<EditLesson>().AsNoTracking().FirstOrDefault(l => l.Id == lessonId);
            if (lesson == null)
                throw new Exception($"Не удалось найти урок по id \'{lessonId}\'");
            return lesson.WeekDayIndex;
        }

        //public bool GetReplaceMode(string groupName)
        //{
        //    if (!groupName.HasValue())
        //        return false;

        //    var replacedGroups = Context.Set<ReplacedGroup>().AsNoTracking()
        //        .Include(rg => rg.Group).AsNoTracking().FirstOrDefault(rg => rg.Group.ShortName == groupName);

        //    if (replacedGroups == null)
        //        return false;

        //    return replacedGroups.IsActive;
        //}

        //public void SetReplaceMode(string groupName, bool isEnabled)
        //{
        //    if (!groupName.HasValue())
        //        return;

        //    var replacedGroup = Context.Set<ReplacedGroup>().Include(rg => rg.Group)
        //        .FirstOrDefault(rg => rg.Group.ShortName == groupName);

        //    if (replacedGroup == null)
        //        replacedGroup = CreateNewReplacedGroup(groupName);

        //    replacedGroup.IsActive = isEnabled;
        //    Context.SaveChanges();
        //}

        //public void SetReplaceToLesson(ValueChangingDto data)
        //{
        //    var lesson = Context.Set<EditLesson>().Include(l => l.LessonData).AsNoTracking().FirstOrDefault(l => l.Id == data.LessonId);
        //    if (lesson == null)
        //        ErrorManager.DatabaseError(DbErrors.ItemNotFound, $"не найден урок с id \'{data.LessonId}\'");

        //    var replace = Context.Set<EditReplace>().Include(lr => lr.LessonData).FirstOrDefault(lr => lr.ReplaceLessonId == lesson.Id);

        //    if (replace == null)
        //        replace = CreateNewReplace(lesson.Id, lesson.GroupId);
            
        //    // Немного странных махинаций. В случае замен, данные урока ставятся замене полностью, поэтому
        //    // следует провести их для сохранности данных

        //    // сохраняем отпечаток данных замены
        //    var dTemp = replace.LessonData.DisciplineId;
        //    var tTemp = replace.LessonData.TeacherId;
        //    var cTemp = replace.LessonData.CabinetId;

        //    // выставляем замене данны урока
        //    replace.LessonData.DisciplineId = lesson.LessonData.DisciplineId;
        //    replace.LessonData.TeacherId = lesson.LessonData.TeacherId;
        //    replace.LessonData.CabinetId = lesson.LessonData.CabinetId;

        //    // возвращаем данные замены, если они есть
        //    if (dTemp != null)
        //        replace.LessonData.DisciplineId = dTemp;
        //    if (tTemp != null)
        //        replace.LessonData.TeacherId = tTemp;
        //    if (cTemp != null)
        //        replace.LessonData.CabinetId = cTemp;

        //    // ставим выбранное значение
        //    SetLessonData(replace.LessonData, data.ColumnDataType, data.Value);
        //}

        public void CleanLesson(Guid lessonId)
        {
            var lesson = Context.Set<EditLesson>().AsNoTracking().FirstOrDefault(l => l.Id == lessonId);
            if (lesson == null)
                ErrorManager.DatabaseError(DbErrors.ItemNotFound, $"не найден урок с id \'{lessonId}\'");

            var lessonData = Context.Set<LessonData>().FirstOrDefault(ld => ld.Id == lesson.LessonDataId);
            if (lessonData == null)
                ErrorManager.DatabaseError(DbErrors.ItemNotFound, $"не найдены данные урока по id \'{lesson.LessonDataId}\'");

            lessonData.DisciplineId = null;
            lessonData.TeacherId = null;
            lessonData.CabinetId = null;

            Context.UpdateEntity<LessonData>(lessonData);
            Context.SaveChangesAndDetach();
        }

        public void SplitLesson(Guid lessonId)
        {
            var lesson = Context.Set<EditLesson>().AsNoTracking().FirstOrDefault(l => l.Id == lessonId);
            if (lesson == null)
                ErrorManager.DatabaseError(DbErrors.ItemNotFound, $"не найден урок с id \'{lessonId}\'");

            MergeLesson(lessonId);
            var lessonData = CreateNewLessonData();

            var cloven = new EditCloven() { Id = new Guid(), LessonDataId = lessonData.Id, EditLessonId = lessonId };
            Context.Set<EditCloven>().Add(cloven);
        }

        public void MergeLesson(Guid lessonId)
        {
            var lesson = Context.Set<EditLesson>().AsNoTracking().FirstOrDefault(l => l.Id == lessonId);
            if (lesson == null)
                ErrorManager.DatabaseError(DbErrors.ItemNotFound, $"не найден урок с id \'{lessonId}\'");

            var cloven = Context.Set<EditCloven>().Where(ec => ec.EditLessonId == lessonId);
            Context.Set<EditCloven>().RemoveRange(cloven);
            Context.SaveChangesAndDetach();
        }

        public void SetValueInLesson(ValueChangingDto data)
        {
            var lesson = Context.Set<EditLesson>().AsNoTracking().FirstOrDefault(l => l.Id == data.LessonId);
            if (lesson == null)
                ErrorManager.DatabaseError(DbErrors.ItemNotFound, $"не найден урок с id \'{data.LessonId}\'");

            var lessonData = Context.Set<LessonData>().FirstOrDefault(ld => ld.Id == lesson.LessonDataId);
            if (lessonData == null)
                ErrorManager.DatabaseError(DbErrors.ItemNotFound, $"не найдены данные урока по id \'{lesson.LessonDataId}\'");

            SetLessonData(lessonData, data.ColumnDataType, data.Value);
        }

        private void SetLessonData(LessonData lessonData, ColumnDataTypes columnDataType, string value)
        {
            switch (columnDataType)
            {
                case ColumnDataTypes.Discipline:
                    var disciplineId = Context.GetAllEntities<Discipline>().FirstOrDefault(discipline => discipline.Name == value).Id;
                    lessonData.DisciplineId = disciplineId;
                    break;
                case ColumnDataTypes.Teacher:
                    var teacherId = Context.GetAllEntities<Teacher>().FirstOrDefault(teacher => teacher.FullName == value).Id;
                    lessonData.TeacherId = teacherId;
                    break;
                case ColumnDataTypes.Cabinet:
                    var cabinetId = Context.GetAllEntities<Cabinet>().FirstOrDefault(cabinet => cabinet.ShortName == value).Id;
                    lessonData.CabinetId = cabinetId;
                    break;
            }

            Context.UpdateEntity<LessonData>(lessonData);
            Context.SaveChangesAndDetach();
        }

        public List<NotificationDto> CheckGroupData(string groupShortName)
        {
            if (!groupShortName.HasValue())
                return null;

            var notiList = new List<NotificationDto>();
            var group = Context.Set<Group>().AsNoTracking().FirstOrDefault(group => group.ShortName == groupShortName);
            if (group == null)
                return null;

            // - Проверки
            CheckCollisionsByGroup(notiList, group.Id);
            // - Проверки

            return notiList;
        }

        #region Проверки для уведомлений
        public List<NotificationDto> CheckLessonCollisions(Guid lessonId, List<NotificationDto> notiList)
        {
            notiList ??= new List<NotificationDto>();
            var checkingLesson = Context.Set<EditLesson>().AsNoTracking()
                .Include(lesson => lesson.LessonData).AsNoTracking()
                .FirstOrDefault(lesson => lesson.Id == lessonId);
            string collisionErrorTitle = "Обнаружена коллизия данных";
            string collisionErrorDescription = "Данные пересекаются с другой группой: ";

            var parallelLessons = Context.Set<EditLesson>().AsNoTracking()
                .Include(lesson => lesson.Group).AsNoTracking()
                .Where(lesson =>
                    lesson.WeekDayIndex == checkingLesson.WeekDayIndex
                    && lesson.OrderNumber == checkingLesson.OrderNumber
                    && lesson.GroupId != checkingLesson.GroupId)
                .Include(lesson => lesson.LessonData).AsNoTracking();
            // Проверка дисциплины
            var disciplineCollisions = parallelLessons.Where(lesson => 
                    lesson.LessonData.DisciplineId != null 
                    && lesson.LessonData.DisciplineId == checkingLesson.LessonData.DisciplineId);
            foreach (var collisionLesson in disciplineCollisions)
            {
                notiList.Add(new NotificationDto()
                {
                    Type = NotificationTypes.Error,
                    Title = collisionErrorTitle,
                    WeekDay = checkingLesson.WeekDayIndex,
                    OrderNumber = checkingLesson.OrderNumber,
                    ColumnType = DataContexts.DisciplinesData,
                    Description = $"{collisionErrorDescription}{collisionLesson.Group.ShortName}"
                });
            }
            // Проверка дисциплины
            var teacherCollisions = parallelLessons.Where(lesson =>
                    lesson.LessonData.TeacherId != null
                    && lesson.LessonData.TeacherId == checkingLesson.LessonData.TeacherId);
            foreach (var collisionLesson in teacherCollisions)
            {
                notiList.Add(new NotificationDto()
                {
                    Type = NotificationTypes.Error,
                    Title = collisionErrorTitle,
                    WeekDay = checkingLesson.WeekDayIndex,
                    OrderNumber = checkingLesson.OrderNumber,
                    ColumnType = DataContexts.TeachersData,
                    Description = $"{collisionErrorDescription}{collisionLesson.Group.ShortName}"
                });
            }
            // Проверка кабинета
            var cabinetCollisions = parallelLessons.Where(lesson =>
                    lesson.LessonData.CabinetId != null
                    && lesson.LessonData.CabinetId == checkingLesson.LessonData.CabinetId);
            foreach (var collisionLesson in cabinetCollisions)
            {
                notiList.Add(new NotificationDto()
                {
                    Type = NotificationTypes.Error,
                    Title = collisionErrorTitle,
                    WeekDay = checkingLesson.WeekDayIndex,
                    OrderNumber = checkingLesson.OrderNumber,
                    ColumnType = DataContexts.CabinetsData,
                    Description = $"{collisionErrorDescription}{collisionLesson.Group.ShortName}"
                });
            }

            return notiList;
        }

        private List<NotificationDto> CheckCollisionsByGroup(List<NotificationDto> notiList, Guid groupId)
        {
            //notiList ??= new List<NotificationDto>();
            var lessons = Context.Set<EditLesson>().AsNoTracking().Where(lesson => lesson.GroupId == groupId);
            foreach(var lesson in lessons)
            {
                CheckLessonCollisions(lesson.Id, notiList);
            }
            return notiList;
        }
        #endregion

        /// <summary> Возвращает новую запись урока с ID, днём недели и порядковым номером </summary>
        private LessonDto CreateEmptyLesson(WeekDays weekDay, int orderNumber, string groupShortName)
        {
            var lessonData = CreateNewLessonData();

            var group = Context.GetAllEntities<Group>(false).FirstOrDefault(group => group.ShortName == groupShortName);
            var lesson = new EditLesson()
            {
                Id = Guid.NewGuid(),
                WeekDayIndex = weekDay,
                OrderNumber = orderNumber,
                GroupId = group.Id,
                LessonDataId = lessonData.Id
            };
            var lessonDto = new LessonDto()
            {
                Id = lesson.Id,
                WeekDayIndex = lesson.WeekDayIndex,
                OrderNumber = lesson.OrderNumber,
                Group = group.ShortName,
                IsReplaced = false
            };
            Context.AddEntity<EditLesson>(lesson);
            Context.SaveChanges();

            return lessonDto;
        }

        //private ReplacedGroup CreateNewReplacedGroup(string groupName)
        //{
        //    var group = Context.Set<Group>().AsNoTracking().FirstOrDefault(g => g.ShortName == groupName);

        //    var replacedGroup = new ReplacedGroup()
        //    {
        //        Id = Guid.NewGuid(),
        //        GroupId = group.Id,
        //        IsActive = false
        //    };

        //    Context.AddEntity<ReplacedGroup>(replacedGroup);
        //    Context.SaveChanges();

        //    return replacedGroup;
        //}

        //private EditReplace CreateNewReplace(Guid replaceLessonId, Guid groupId)
        //{
        //    var lessonData = CreateNewLessonData();

        //    var replacedGroup = Context.Set<ReplacedGroup>().FirstOrDefault(rg => rg.GroupId == groupId);

        //    var lessonReplace = new EditReplace()
        //    {
        //        Id = Guid.NewGuid(),
        //        LessonDataId = lessonData.Id,
        //        ReplacedGroupId = replacedGroup.Id,
        //        ReplaceLessonId = replaceLessonId
        //    };

        //    Context.AddEntity<EditReplace>(lessonReplace);
        //    Context.SaveChanges();

        //    return lessonReplace;
        //}

        private LessonData CreateNewLessonData()
        {
            // Создание ячейки данных для урока
            var lessonData = new LessonData() { Id = Guid.NewGuid() };
            Context.AddEntity<LessonData>(lessonData);
            Context.SaveChanges();

            return lessonData;
        }


        // -------------
        public ObservableCollection<LessonDto> LoadDay(WeekDays weekDay, int lessonsPerDay, string groupShortName)
        {
            if (!groupShortName.HasValue())
                return null;

            var dayCollection = new ObservableCollection<LessonDto>();

            // Получение всех уроков для данной пары дня недели и группы
            var lessons = Context.Set<EditLesson>()
                .Include(lesson => lesson.Group)
                .Where(lesson => lesson.WeekDayIndex == weekDay && lesson.Group.ShortName == groupShortName)
                .ToList();
            for (int orderNumber = 1; orderNumber <= lessonsPerDay; orderNumber++)
            {
                var lesson = lessons.FirstOrDefault(lesson => lesson.OrderNumber == orderNumber);
                LessonDto lessonDto = null;
                if (lesson != null)
                {
                    lessonDto = new LessonDto()
                    {
                        Id = lesson.Id,
                        WeekDayIndex = lesson.WeekDayIndex,
                        OrderNumber = lesson.OrderNumber,
                        Group = lesson.Group.ShortName
                    };
                    //FillLessonData(lessonDto);
                }
                else
                    lessonDto = CreateEmptyLesson(weekDay, orderNumber, groupShortName);

                dayCollection.Add(lessonDto);
            }
            Context.DetachAll();                                                // Перестраховка от сохранения отслеживания записей, полученных в рамках 
                                                                                // данного метода. Действительно ли это здесь нужно?
            return dayCollection;
        }

        public void UpdateDay(ObservableCollection<LessonDto> dayCollection)
        {
            if (dayCollection == null)
                return;

            for (int i = 0; i < dayCollection.Count; i++)
                UpdateLesson(dayCollection, dayCollection[i].Id);
        }

        public void UpdateLesson(ObservableCollection<LessonDto> dayCollection, Guid lessonId)
        {
            var lessonDto = dayCollection.FirstOrDefault(ldto => ldto.Id == lessonId);
            UpdateLesson(lessonDto);
        }

        public void UpdateLesson(LessonDto lessonDto)
        {
            var lessonDB = Context.Set<EditLesson>().AsNoTracking()
                .Include(lesson => lesson.Group).AsNoTracking()
                .FirstOrDefault(lesson => lesson.Id == lessonDto.Id);

            lessonDto.Group = lessonDB.Group?.ShortName;
            lessonDto.WeekDayIndex = lessonDB.WeekDayIndex;
            lessonDto.OrderNumber = lessonDB.OrderNumber;

            //FillLessonData(lessonDto);
        }

        //private void FillLessonData(LessonDto lessonDto)
        //{
        //    var lesson = Context.Set<EditLesson>().AsNoTracking().FirstOrDefault(l => l.Id == lessonDto.Id);
            
        //    var lessonData = Context.Set<LessonData>()
        //                .Where(lessonData => lessonData.Id == lesson.LessonDataId)
        //                .Include(lessonData => lessonData.Discipline)
        //                .Include(lessonData => lessonData.Teacher)
        //                .Include(lessonData => lessonData.Cabinet).FirstOrDefault();
        //    if (lessonData == null)
        //        ErrorManager.DatabaseError(DbErrors.ItemNotFound, $"не найдены данные урока по id \'{lesson.LessonDataId}\'");

        //    lessonDto.Discipline = lessonData.Discipline?.Name;
        //    lessonDto.Teacher = lessonData.Teacher?.FullName;
        //    lessonDto.Cabinet = lessonData.Cabinet?.ShortName;

        //    // Проверка на замены, УСТАНОВКА ФЛАГА
        //    if (Context.Set<ReplacedGroup>().AsNoTracking().FirstOrDefault(x => x.GroupId == lesson.GroupId)?.IsActive ?? false)
        //    {
        //        var replace = Context.Set<EditReplace>().AsNoTracking()
        //            .Include(lr => lr.LessonData.Discipline)
        //            .Include(lr => lr.LessonData.Teacher)
        //            .Include(lr => lr.LessonData.Cabinet)
        //            .FirstOrDefault(lr => lr.ReplaceLessonId == lesson.Id);
        //        if (replace != null)
        //        {
        //            lessonDto.IsReplaced = true;
        //            lessonDto.Discipline = replace.LessonData.Discipline?.Name;
        //            lessonDto.Teacher = replace.LessonData.Teacher?.FullName;
        //            lessonDto.Cabinet = replace.LessonData.Cabinet?.ShortName;
        //        }
        //    }
        //}
        // -------------
    }
}
