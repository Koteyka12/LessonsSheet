using LessonsSheet.Context.Interfaces;
using Site = LessonsSheet.Entities.Site;
using LessonsSheet.Entities.Storage;
using LessonsSheet.SiteContext.Interfaces;
using LessonsSheet.Workers.Base;
using LessonsSheet.Workers.Interfaces;
using System.Linq;
using System;
using LessonsSheet.Entities;
using Microsoft.EntityFrameworkCore;
using LessonsSheet.Settings.Interfaces;
using LessonsSheet.Settings.KeysDicts;
using LessonsSheet.Common.Enums;

namespace LessonsSheet.Workers
{
    public class SiteWorker : ContextWorker, ISiteWorker
    {
        private readonly ISiteContextFactory mSiteContextFactory;
        private readonly ISheetLoader mSheetLoader;
        private readonly ISettingsManager mSettingsManager;

        private ISiteContext SiteContext { get { return mSiteContextFactory.GetContext(); } }

        public SiteWorker(IContextFactory contextFactory,
            ISiteContextFactory siteContextFactory,
            ISheetLoader sheetLaoder,
            ISettingsManager settingsManager)
            : base(contextFactory)
        {
            mSiteContextFactory = siteContextFactory;
            mSheetLoader = sheetLaoder;
            mSettingsManager = settingsManager;
        }

        public void UploadSheet()
        {
            UploadSheetInfo();
            UploadGroups();
            UploadTeachers();
            UploadLessons();
        }

        private void UploadSheetInfo()
        {
            var sheet = Context.Set<Sheet>().AsNoTracking().FirstOrDefault();
            var sheetData = new Site.SheetData()
            {
                Id = Guid.NewGuid(),
                DateStart = sheet.DateStart,
                DateEnd = sheet.DateEnd,
                IsEven = sheet.IsEven,
                IsReplaced = sheet.IsReplaced,
                ActualEditDate = sheet.ActualEditDate
            };

            SiteContext.Set<Site.SheetData>().Add(sheetData);
            SiteContext.SaveChangesAndDetach();
        }

        private void UploadGroups()
        {
            var groups = Context.Set<Group>().AsNoTracking().Distinct();
            foreach(var group in groups)
            {
                var siteGroup = new Site.Group()
                {
                    Id = Guid.NewGuid(),
                    ShortName = group.ShortName
                };
                SiteContext.Set<Site.Group>().Add(siteGroup);
            }
            SiteContext.SaveChangesAndDetach();
        }

        private void UploadTeachers()
        {
            var teachers = Context.Set<Teacher>().AsNoTracking().Distinct();
            foreach (var teacher in teachers)
            {
                var siteTeacher = new Site.Teacher()
                {
                    Id = Guid.NewGuid(),
                    FullName = teacher.FullName
                };
                SiteContext.Set<Site.Teacher>().Add(siteTeacher);
            }
            SiteContext.SaveChangesAndDetach();
        }

        private void UploadLessons()
        {
            int maxPerDay = (int)mSettingsManager.ConstructorSettingsGet<long>(ConstructorSettingsKeys.LessonsPerDay);

            for(WeekDays weekDay = WeekDays.Monday; weekDay < WeekDays.Saturday; weekDay++)
            {
                var lessonDtos = mSheetLoader.GetLessonDtos(weekDay, maxPerDay).OrderBy(x => x.Group)
                    .ThenBy(x => x.WeekDayIndex).ThenBy(x => x.OrderNumber);

                foreach (var editLesson in lessonDtos)
                {
                    var siteLesson = new Site.Lesson()
                    {
                        Id = Guid.NewGuid(),
                        Group = editLesson.Group,
                        WeekDayIndex = editLesson.WeekDayIndex,
                        OrderNumber = editLesson.OrderNumber,
                        Discipline = editLesson.Discipline,
                        Teacher = editLesson.Teacher,
                        Cabinet = editLesson.Cabinet
                    };
                    SiteContext.Set<Site.Lesson>().Add(siteLesson);
                }
            }

            SiteContext.SaveChangesAndDetach();
        }
    }
}
