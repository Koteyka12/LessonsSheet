using AutoMapper;
using LessonsSheet.BusinessLayerExtensions;
using LessonsSheet.Common.Enums;
using LessonsSheet.Context.Interfaces;
using LessonsSheet.Dto;
using LessonsSheet.Dto.StorageDtos;
using LessonsSheet.Entities;
using LessonsSheet.Entities.Main;
using LessonsSheet.Entities.Storage;
using LessonsSheet.Workers.Base;
using LessonsSheet.Workers.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace LessonsSheet.Workers
{
    public class SheetLoader : ContextWorker, ISheetLoader
    {
        private readonly IMapper mMapper;

        public SheetLoader(IContextFactory contextFactory,
            IMapper mapper)
            : base(contextFactory)
        {
            mMapper = mapper;
        }

        public IEnumerable<SheetInfoDto> GetSheetsList()
        {
            var sheets = Context.Set<Sheet>().AsNoTracking();
            List<SheetInfoDto> sheetList = new List<SheetInfoDto>();
            foreach(var sheet in sheets)
            {
                var sheetDto = new SheetInfoDto();
                mMapper.Map(sheet, sheetDto);
                sheetList.Add(sheetDto);
            }
            return sheetList;
        }
        
        public Sheet CreateNewSheet()
        {
            //PrepareActiveSheetTable();
            var newSheet = CreateSheet();
            return newSheet;
            //return ActivateSheet(newSheetGuid).Id;
        }

        //public bool CheckDictionaryComplete(Guid sheetId)
        //{
        //    var lessons = Context.Set<Lesson>().AsNoTracking().Where(l => l.SheetId == sheetId);

        //    var groups = Context.Set<Group>().AsNoTracking().Select(g => g.ShortName);
        //    var disciplines = Context.Set<Discipline>().AsNoTracking().Select(g => g.Name);
        //    var teachers = Context.Set<Teacher>().AsNoTracking().Select(g => g.FullName);
        //    var cabinets = Context.Set<Cabinet>().AsNoTracking().Select(g => g.ShortName);

        //    var lessonsIds = lessons.Select(l => l.Id);
        //    var replaces = Context.Set<Replace>().AsNoTracking().Where(r => lessonsIds.Contains(r.LessonId));

        //    var сlovenIds = lessons.Select(l => l.ClovenId).Union(replaces.Select(r => r.ClovenId)).Where(id => id != null);
        //    var clovens = Context.Set<Cloven>().AsNoTracking().Where(cl => сlovenIds.Contains(cl.Id));

        //    if(groups.Count() > 0)
        //    {
        //        var lG = lessons.Select(r => r.Group).Distinct().Where(x => x != null);
        //        bool gCheck = lG.Any(value => !groups.Contains(value));

        //        if (gCheck)
        //            return false;
        //    }

        //    if(disciplines.Count() > 0)
        //    {
        //        var lD = lessons.Select(r => r.Discipline).Distinct().Where(x => x!= null);
        //        bool dCheck = lD.Any(value => !disciplines.Contains(value));
        //        var rD = replaces.Select(r => r.Discipline).Distinct().Where(x => x != null);
        //        bool dRCheck = rD.Any(value => !disciplines.Contains(value));
        //        var cD = replaces.Select(r => r.Discipline).Distinct().Where(x => x != null);
        //        bool dCCheck = cD.Any(value => !disciplines.Contains(value));

        //        if (dCheck || dRCheck || dCCheck)
        //            return false;
        //    }

        //    if (teachers.Count() > 0)
        //    {
        //        var lT = lessons.Select(r => r.Teacher).Distinct().Where(x => x != null);
        //        bool tCheck = lT.Any(value => !teachers.Contains(value));
        //        var rT = replaces.Select(r => r.Teacher).Distinct().Where(x => x != null);
        //        bool tRCheck = rT.Any(value => !teachers.Contains(value));
        //        var cT = replaces.Select(r => r.Teacher).Distinct().Where(x => x != null);
        //        bool tCCheck = cT.Any(value => !teachers.Contains(value));

        //        if (tCheck || tRCheck || tCCheck)
        //            return false;
        //    }

        //    if (cabinets.Count() > 0)
        //    {
        //        var lC = lessons.Select(r => r.Cabinet).Distinct().Where(x => x != null);
        //        bool cCheck = lC.Any(value => !cabinets.Contains(value));
        //        var rC = replaces.Select(r => r.Cabinet).Distinct().Where(x => x != null);
        //        bool cRCheck = rC.Any(value => !cabinets.Contains(value));
        //        var cC = replaces.Select(r => r.Cabinet).Distinct().Where(x => x != null);
        //        bool cCCheck = cC.Any(value => !cabinets.Contains(value));

        //        if (cCheck || cRCheck || cCCheck)
        //            return false;
        //    }

        //    return true;
        //}

        //public void CompleteDictionaries(Guid sheetId)
        //{
        //    var lessons = Context.Set<Lesson>().AsNoTracking().Where(l => l.SheetId == sheetId);
        //    CompleteGroups(lessons);
        //    var lessonsIds = lessons.Select(l=>l.Id);
        //    var replaces = Context.Set<Replace>().AsNoTracking().Where(r => lessonsIds.Contains(r.LessonId));
        //    var сlovenIds = lessons.Select(l => l.ClovenId).Union(replaces.Select(r => r.ClovenId)).Where(id=>id!=null);
        //    var clovens = Context.Set<Cloven>().AsNoTracking().Where(cl => сlovenIds.Contains(cl.Id));
        //    CompleteDisciplines(lessons, replaces, clovens);
        //    CompleteTeachers(lessons, replaces, clovens);
        //    CompleteCabinets(lessons, replaces, clovens);
        //}

        #region Complete Dictionaries Methods
        //private void CompleteGroups(IQueryable<Lesson> lessons)
        //{
        //    var groups = lessons.Select(l => l.Group).Distinct();
        //    groups = groups.Where(x => x != null);
        //    var gValues = Context.Set<Group>().AsNoTracking().Select(g => g.ShortName).Distinct();
        //    var gAdd = groups.Where(value => gValues.Count() > 0 && !gValues.Contains(value));
        //    foreach(var groupName in gAdd)
        //    {
        //        var group = new Group() { Id = Guid.NewGuid(), ShortName = groupName, Course = GroupCourses.Undefined};
        //        Context.Set<Group>().Add(group);
        //    }
        //}
        //private void CompleteDisciplines(IQueryable<Lesson> lessons, IQueryable<Replace> replaces, IQueryable<Cloven> clovens)
        //{
        //    var disciplines = lessons.Select(l => l.Discipline).Union(replaces.Select(r => r.Discipline)).Union(clovens.Select(c => c.SecondDiscipline)).Distinct();
        //    disciplines = disciplines.Where(x => x != null);
        //    var dValues = Context.Set<Discipline>().AsNoTracking().Select(d => d.Name).Distinct();
        //    var dAdd = disciplines.Where(value => dValues.Count() > 0 && !dValues.Contains(value));
        //    foreach (var disciplineName in dAdd)
        //    {
        //        var discipline = new Discipline() { Id = Guid.NewGuid(), Name = disciplineName };
        //        Context.Set<Discipline>().Add(discipline);
        //    }
        //}
        //private void CompleteTeachers(IQueryable<Lesson> lessons, IQueryable<Replace> replaces, IQueryable<Cloven> clovens)
        //{
        //    var teachers = lessons.Select(l => l.Teacher).Union(replaces.Select(r => r.Teacher)).Union(clovens.Select(c => c.SecondTeacher)).Distinct();
        //    teachers = teachers.Where(x => x != null);
        //    var tValues = Context.Set<Teacher>().AsNoTracking().Select(t => t.FullName).Distinct();
        //    var tAdd = teachers.Where(value => tValues.Count() > 0 && !tValues.Contains(value));
        //    foreach (var teacherName in tAdd)
        //    {
        //        var teacher = new Teacher() { Id = Guid.NewGuid(), FullName = teacherName };
        //        Context.Set<Teacher>().Add(teacher);
        //    }
        //}
        //private void CompleteCabinets(IQueryable<Lesson> lessons, IQueryable<Replace> replaces, IQueryable<Cloven> clovens)
        //{
        //    var cabinets = lessons.Select(l => l.Cabinet).Union(replaces.Select(r => r.Cabinet)).Union(clovens.Select(c => c.SecondCabinet)).Distinct();
        //    cabinets = cabinets.Where(x => x != null);
        //    var cValues = Context.Set<Cabinet>().AsNoTracking().Select(c => c.FullName).Distinct();
        //    var cAdd = cabinets.Where(value => cValues.Count() > 0 && !cValues.Contains(value));
        //    foreach (var cabinetName in cAdd)
        //    {
        //        var cabinet = new Cabinet() { Id = Guid.NewGuid(), ShortName = cabinetName };
        //        Context.Set<Cabinet>().Add(cabinet);
        //    }
        //}
        #endregion

        //public void OpenExisting(Guid sheetId)
        //{
        //    PrepareActiveSheetTable();
        //    var activeSheetId = ActivateSheet(sheetId).Id; 
        //    foreach (var lessonDto in LoadSheet(sheetId, false))
        //    {
        //        var editLesson = new EditLesson() { Id = Guid.NewGuid(), SheetId = activeSheetId };
        //        mMapper.Map(lessonDto, editLesson);
        //        editLesson.GroupId = Context.Set<Group>().AsNoTracking().FirstOrDefault(g => g.ShortName == lessonDto.Group).Id;
        //        var lessonData = new LessonData() { Id = Guid.NewGuid() };
        //        lessonData.DisciplineId = Context.Set<Discipline>().AsNoTracking().FirstOrDefault(d => d.Name == lessonDto.Discipline).Id;
        //        lessonData.TeacherId = Context.Set<Teacher>().AsNoTracking().FirstOrDefault(t => t.FullName == lessonDto.Teacher).Id;
        //        lessonData.CabinetId = Context.Set<Cabinet>().AsNoTracking().FirstOrDefault(c => c.ShortName == lessonDto.Cabinet).Id;
        //        Context.Set<LessonData>().Add(lessonData);
        //        editLesson.LessonDataId = lessonData.Id;

        //        if (lessonDto.SecondDiscipline != null
        //        || lessonDto.SecondTeacher != null
        //        || lessonDto.SecondCabinet != null)
        //        {
        //            var cloven = new EditCloven() { Id = Guid.NewGuid(), EditLessonId = editLesson.Id };
        //            var clovenLessonData = new LessonData() { Id = Guid.NewGuid() };
        //            clovenLessonData.DisciplineId = Context.Set<Discipline>().AsNoTracking().FirstOrDefault(d => d.Name == lessonDto.SecondDiscipline).Id;
        //            clovenLessonData.TeacherId = Context.Set<Teacher>().AsNoTracking().FirstOrDefault(t => t.FullName == lessonDto.SecondTeacher).Id;
        //            clovenLessonData.CabinetId = Context.Set<Cabinet>().AsNoTracking().FirstOrDefault(c => c.ShortName == lessonDto.SecondCabinet).Id;
        //            Context.Set<LessonData>().Add(clovenLessonData);
        //            cloven.LessonDataId = clovenLessonData.Id;
        //            Context.Set<EditCloven>().Add(cloven);
        //        }
        //        Context.Set<EditLesson>().Add(editLesson);
        //        Context.SaveChangesAndDetach();
        //    }
        //}

        //public void SaveSheet()
        //{
        //    var activeSheet = Context.Set<ActiveSheet>().AsNoTracking().FirstOrDefault();
        //    if (activeSheet == null)
        //        return;
        //    foreach(var lessonDto in GetEditData(activeSheet.SheetId))
        //    {
        //        WriteDataInSheet(lessonDto);
        //    }
        //}

        public byte[] WriteSheetToFile()
        {
            var currentSheet = Context.Set<Sheet>().AsNoTracking().FirstOrDefault();
            if (currentSheet == null)
                return null;

            var sheetDto = new SheetDto();
            var sheetInfoDto = new SheetInfoDto();
            mMapper.Map(currentSheet, sheetInfoDto);
            sheetDto.SheetInfo = sheetInfoDto;
            sheetDto.LessonDatas = Context.Set<LessonData>().AsNoTracking().ToList();
            sheetDto.Lessons = Context.Set<EditLesson>().AsNoTracking().ToList();
            sheetDto.Replaces = Context.Set<EditReplace>().AsNoTracking().ToList();
            sheetDto.Clovens = Context.Set<EditCloven>().AsNoTracking().ToList();

            return JsonSerializer.SerializeToUtf8Bytes(sheetDto);
        }

        public void ReadSheetFromFile(byte[] filedata)
        {
            var readOnlySpan = new ReadOnlySpan<byte>(filedata);
            var sheetDto = JsonSerializer.Deserialize<SheetDto>(readOnlySpan);

            ClearEditSection();

            var sheet = new Sheet();
            mMapper.Map(sheetDto.SheetInfo, sheet);
            Context.Set<Sheet>().Add(sheet);

            Context.Set<LessonData>().AddRange(sheetDto.LessonDatas);
            Context.Set<EditLesson>().AddRange(sheetDto.Lessons);
            Context.Set<EditReplace>().AddRange(sheetDto.Replaces);
            Context.Set<EditCloven>().AddRange(sheetDto.Clovens);

            Context.SaveChangesAndDetach();
        }

        private IEnumerable<FullLessonDataDto> GetEditData(Guid sheetId)
        {
            var lessons = Context.Set<EditLesson>().AsNoTracking().Include(el=>el.Sheet)
                .Where(l => l.Sheet.Id == sheetId).Include(l => l.Group).AsNoTracking()
                .Include(l => l.LessonData.Discipline).AsNoTracking()
                .Include(l => l.LessonData.Teacher).AsNoTracking()
                .Include(l => l.LessonData.Cabinet).AsNoTracking();
            foreach(var lesson in lessons)
            {
                var lessonDto = new FullLessonDataDto();
                mMapper.Map(lesson, lessonDto);
                lessonDto.SheetId = sheetId;
                lessonDto.Group = lesson.Group.ShortName;

                lessonDto.Discipline = lesson.LessonData.Discipline?.Name;
                lessonDto.Teacher = lesson.LessonData.Teacher?.FullName;
                lessonDto.Cabinet = lesson.LessonData.Cabinet?.ShortName;

                var editCloven = Context.Set<EditCloven>().AsNoTracking()
                    .Include(ec => ec.LessonData.Discipline).AsNoTracking()
                    .Include(ec => ec.LessonData.Teacher).AsNoTracking()
                    .Include(ec => ec.LessonData.Cabinet).AsNoTracking().FirstOrDefault(ec => ec.EditLessonId == lesson.Id);
                if (editCloven != null)
                {
                    lessonDto.SecondDiscipline = editCloven.LessonData.Discipline?.Name;
                    lessonDto.SecondTeacher = editCloven.LessonData.Teacher?.FullName;
                    lessonDto.SecondCabinet = editCloven.LessonData.Cabinet?.ShortName;
                }

                var editReplaces = Context.Set<EditReplace>().AsNoTracking().Where(er=>er.EditLessonId == lesson.Id)
                    .Include(er => er.LessonData.Discipline).AsNoTracking()
                    .Include(er => er.LessonData.Teacher).AsNoTracking()
                    .Include(er => er.LessonData.Cabinet).AsNoTracking();
                if (editReplaces != null && editReplaces.Count() > 0)
                {
                    lessonDto.ReplaceDtos = new List<ReplaceDto>();
                    foreach(var editReplace in editReplaces)
                    {
                        var replaceDto = new ReplaceDto();
                        mMapper.Map(editReplace, replaceDto);
                        replaceDto.Discipline = editReplace.LessonData.Discipline?.Name;
                        replaceDto.Teacher = editReplace.LessonData.Teacher?.FullName;
                        replaceDto.Cabinet = editReplace.LessonData.Cabinet?.ShortName;
                        var replaceEditCloven = Context.Set<EditCloven>().AsNoTracking()
                            .Include(ec => ec.LessonData.Discipline).AsNoTracking()
                            .Include(ec => ec.LessonData.Teacher).AsNoTracking()
                            .Include(ec => ec.LessonData.Cabinet).AsNoTracking().FirstOrDefault(ec => ec.EditLessonId == editReplace.Id);
                        if(replaceEditCloven != null)
                        {
                            replaceDto.SecondDiscipline = replaceEditCloven.LessonData.Discipline?.Name;
                            replaceDto.SecondTeacher = replaceEditCloven.LessonData.Teacher?.FullName;
                            replaceDto.SecondCabinet = replaceEditCloven.LessonData.Cabinet?.ShortName;
                        }
                        lessonDto.ReplaceDtos.Add(replaceDto);
                    }
                }

                yield return lessonDto;
            }
        }

        public SheetInfoDto OpenLocalSheet()
        {
            var sheet = Context.Set<Sheet>().AsNoTracking().FirstOrDefault();
            if (sheet == null)
                sheet = CreateNewSheet();

            var sheetInfoDto = new SheetInfoDto();
            mMapper.Map(sheet, sheetInfoDto);
            return sheetInfoDto;
        }

        public void UpdateSheetData(SheetInfoDto dto)
        {
            var sheet = new Sheet();
            mMapper.Map(dto, sheet);
            Context.Set<Sheet>().Update(sheet);
            Context.SaveChanges();
        }

        public void SetEmptyLessons(int maxPerDay)
        {
            var sheetId = Context.Set<Sheet>().AsNoTracking().FirstOrDefault().Id;
            var groupsIds = Context.Set<Group>().Select(g => g.Id);
            foreach(var groupId in groupsIds)
            {
                for (WeekDays weekDay = WeekDays.Monday; weekDay <= WeekDays.Friday; weekDay++)
                {
                    for (int orderNumber = 1; orderNumber <= maxPerDay; orderNumber++)
                    {
                        var editLesson = Context.Set<EditLesson>().AsNoTracking()
                            .FirstOrDefault(el => el.GroupId == groupId && el.WeekDayIndex == weekDay && el.OrderNumber == orderNumber);
                        if(editLesson == null)
                        {
                            editLesson = new EditLesson() { Id = Guid.NewGuid() };
                            editLesson.SheetId = sheetId;
                            editLesson.GroupId = groupId;
                            editLesson.WeekDayIndex = weekDay;
                            editLesson.OrderNumber = orderNumber;
                            var lessonData = new LessonData() { Id = Guid.NewGuid() };
                            editLesson.LessonDataId = lessonData.Id;
                            Context.Set<LessonData>().Add(lessonData);
                            Context.Set<EditLesson>().Add(editLesson);
                            Context.SaveChangesAndDetach();
                        }
                    }
                }
            }
        }

        public IEnumerable<LessonDto> GetLessonDtos(WeekDays weekDay, int maxPerDay)
        {
            var editLessons = Context.Set<EditLesson>().AsNoTracking()
                .Include(el=>el.Group).AsNoTracking()
                .Where(el => el.WeekDayIndex == weekDay && el.OrderNumber <= maxPerDay)
                .Include(el => el.LessonData.Discipline).AsNoTracking()
                .Include(el => el.LessonData.Teacher).AsNoTracking()
                .Include(el => el.LessonData.Cabinet).AsNoTracking();
            return SetLessonDtos(editLessons);
        }

        private IEnumerable<LessonDto> SetLessonDtos(IEnumerable<EditLesson> editLessons)
        {
            var lessonsDtos = new List<LessonDto>();
            foreach (var editLesson in editLessons)
            {
                var lessonDto = new LessonDto();
                editLesson.MapToLessonDto(lessonDto);
                Guid clovenTargetId = editLesson.Id;

                var replace = Context.Set<EditReplace>().AsNoTracking().Where(er => er.EditLessonId == editLesson.Id)
                    .Include(er => er.LessonData.Discipline).AsNoTracking()
                    .Include(er => er.LessonData.Teacher).AsNoTracking()
                    .Include(er => er.LessonData.Cabinet).AsNoTracking()
                    .OrderByDescending(er => er.ReplaceGroup).FirstOrDefault();
                if (replace != null)
                {
                    replace.MapToLessonDto(lessonDto);
                    clovenTargetId = replace.Id;
                }

                var cloven = Context.Set<EditCloven>().AsNoTracking()
                    .Include(ec => ec.LessonData.Discipline).AsNoTracking()
                    .Include(ec => ec.LessonData.Teacher).AsNoTracking()
                    .Include(ec => ec.LessonData.Cabinet).AsNoTracking().FirstOrDefault(ec => ec.EditLessonId == clovenTargetId);
                if (cloven != null)
                    cloven.MapToLessonDto(lessonDto);

                lessonsDtos.Add(lessonDto);
            }

            return lessonsDtos;
        }

        public IEnumerable<LessonDto> GetLessonDtos(WeekDays weekDay, int maxPerDay, string groupName)
        {
            var editLessons = Context.Set<EditLesson>().AsNoTracking().Include(el => el.Group).AsNoTracking()
                .Where(el => el.WeekDayIndex == weekDay && el.OrderNumber <= maxPerDay && el.Group.ShortName == groupName)
                .Include(el => el.LessonData.Discipline).AsNoTracking()
                .Include(el => el.LessonData.Teacher).AsNoTracking()
                .Include(el => el.LessonData.Cabinet).AsNoTracking()
                .OrderBy(el=>el.OrderNumber);
            return SetLessonDtos(editLessons, weekDay, maxPerDay, groupName);
        }

        private IEnumerable<LessonDto> SetLessonDtos(IEnumerable<EditLesson> editLessons, WeekDays weekDay, int maxPerDay, string groupName = null)
        {
            var lessonsDtos = new List<LessonDto>();
            for (int orderNumber = 1; orderNumber <= maxPerDay; orderNumber++)
            {
                var editLesson = editLessons.FirstOrDefault(el => el.WeekDayIndex == weekDay && el.OrderNumber == orderNumber);

                if (editLesson == null && groupName != null)
                {
                    var group = Context.Set<Group>().AsNoTracking().FirstOrDefault(g => g.ShortName == groupName);
                    if (group != null)
                        editLesson = CreateEmptyLesson(group.Id, weekDay, orderNumber);
                }

                var lessonDto = new LessonDto();
                editLesson.MapToLessonDto(lessonDto);
                Guid clovenTargetId = editLesson.Id;

                var replace = Context.Set<EditReplace>().AsNoTracking().Where(er => er.EditLessonId == editLesson.Id)
                    .Include(er => er.LessonData.Discipline).AsNoTracking()
                    .Include(er => er.LessonData.Teacher).AsNoTracking()
                    .Include(er => er.LessonData.Cabinet).AsNoTracking()
                    .OrderByDescending(er => er.ReplaceGroup).FirstOrDefault();
                if (replace != null)
                {
                    replace.MapToLessonDto(lessonDto);
                    clovenTargetId = replace.Id;
                }

                var cloven = Context.Set<EditCloven>().AsNoTracking()
                    .Include(ec => ec.LessonData.Discipline).AsNoTracking()
                    .Include(ec => ec.LessonData.Teacher).AsNoTracking()
                    .Include(ec => ec.LessonData.Cabinet).AsNoTracking().FirstOrDefault(ec => ec.EditLessonId == clovenTargetId);
                if (cloven != null)
                    cloven.MapToLessonDto(lessonDto);

                lessonsDtos.Add(lessonDto);
            }

            return lessonsDtos;
        }

        #region Storage Methods
        //public bool CheckActiveExists()
        //{
        //    var activeSheets = Context.Set<ActiveSheet>().AsNoTracking();
        //    return activeSheets != null && activeSheets.Count() > 0;
        //}

        //private bool CheckSheetEmpty(Guid sheetId)
        //{
        //    return !Context.Set<Lesson>().AsNoTracking().Any(l => l.SheetId == sheetId);
        //}

        //public IEnumerable<FullLessonDataDto> LoadSheet(Guid sheetId, bool isReplaced)
        //{
        //    var lessons = Context.Set<Lesson>().AsNoTracking().Include(l=>l.Cloven).AsNoTracking()
        //        .Where(l=>l.SheetId == sheetId);
        //    IQueryable<Replace> replaces = null;
        //    if (isReplaced)
        //    {
        //        replaces = Context.Set<Replace>().AsNoTracking().Include(r => r.Cloven).AsNoTracking()
        //            .Where(r=> lessons.Select(l => l.Id).Contains(r.LessonId));
        //    }

        //    foreach(var lesson in lessons)
        //    {
        //        var lessonDataDto = new FullLessonDataDto();
        //        mMapper.Map(lesson, lessonDataDto);
        //        if (lesson.Cloven != null)
        //            mMapper.Map(lesson.Cloven, lessonDataDto);

        //        if(replaces != null && replaces.Count() > 0)
        //        {
        //            var lessonReplaces = replaces.Where(lr => lr.LessonId == lesson.Id);
        //            if(lessonReplaces != null)
        //            {
        //                lessonDataDto.ReplaceDtos = new List<ReplaceDto>();
        //                foreach (var lessonReplace in lessonReplaces)
        //                {
        //                    var replaceDto = new ReplaceDto();
        //                    mMapper.Map(lessonReplace, replaceDto);
        //                    if (lessonReplace.Cloven != null)
        //                        mMapper.Map(lessonReplace.Cloven, replaceDto);

        //                    lessonDataDto.ReplaceDtos.Add(replaceDto);
        //                }
        //            }
        //        }

        //        yield return lessonDataDto;
        //    }
        //}

        //public void WriteDataInSheet(FullLessonDataDto lessonDataDto)
        //{
        //    var lesson = new Lesson() { Id = Guid.NewGuid() };
        //    mMapper.Map(lessonDataDto, lesson);

        //    if(lessonDataDto.SecondDiscipline != null
        //        || lessonDataDto.SecondTeacher != null
        //        || lessonDataDto.SecondCabinet != null)
        //    {
        //        var cloven = new Cloven() { Id = Guid.NewGuid() };
        //        mMapper.Map(lessonDataDto, cloven);
        //        lesson.ClovenId = cloven.Id;
        //        Context.AddEntity<Cloven>(cloven);
        //    }
        //    Context.AddEntity<Lesson>(lesson);

        //    if (lessonDataDto.ReplaceDtos != null)
        //    {
        //        foreach(var replaceDto in lessonDataDto.ReplaceDtos)
        //        {
        //            var replace = new Replace() { Id = Guid.NewGuid() };
        //            mMapper.Map(replaceDto, replace);
        //            if(replaceDto.SecondDiscipline != null
        //                || replaceDto.SecondTeacher != null
        //                || replaceDto.SecondCabinet != null)
        //            {
        //                var cloven = new Cloven() { Id = Guid.NewGuid() };
        //                mMapper.Map(replaceDto, cloven);
        //                replace.ClovenId = cloven.Id;
        //                Context.AddEntity<Cloven>(cloven);
        //            }
        //            Context.AddEntity<Replace>(replace);
        //        }
        //    }
        //    Context.SaveChangesAndDetach();
        //}

        public void RemoveSheet(Guid sheetId)
        {
            //var lessonsToDelete = Context.Set<Lesson>().Where(l => l.SheetId == sheetId);
            //var lessonsToDeleteIds = lessonsToDelete.Select(l => l.Id);
            //var lessonsClovensToDeleteIds = lessonsToDelete.Where(l=>l.ClovenId != null).Include(l => l.Cloven).Select(l => l.Cloven);

            //var replacesToDelete = Context.Set<Replace>().Where(r => lessonsToDeleteIds.Contains(r.LessonId));
            //var replacesClovensToDelete = replacesToDelete.Where(r => r.ClovenId != null).Include(r=>r.Cloven).Select(r=>r.Cloven);

            //Context.Set<Replace>().RemoveRange(replacesToDelete);
            //Context.Set<Lesson>().RemoveRange(lessonsToDelete);

            //Context.Set<Cloven>().RemoveRange(replacesClovensToDelete);
            //Context.Set<Cloven>().RemoveRange(lessonsClovensToDeleteIds);

            var sheet = Context.Set<Sheet>().FirstOrDefault();
            Context.Set<Sheet>().Remove(sheet);

            Context.SaveChangesAndDetach();
        }
        #endregion

        #region EditSection Methods
        private void ClearEditSection()
        {
            Context.Clear<EditCloven>();
            Context.Clear<EditReplace>();
            Context.Clear<EditLesson>();
            Context.Clear<LessonData>();
            Context.Clear<Sheet>();

            //var activeSheet = Context.Set<ActiveSheet>().AsNoTracking().FirstOrDefault();
            //if (CheckSheetEmpty(activeSheet.SheetId))
            //    Context.RemoveEntity<Sheet>(activeSheet.SheetId);

            //Context.Clear<ActiveSheet>();
            Context.SaveChangesAndDetach();
        }
        #endregion

        //private void PrepareActiveSheetTable()
        //{
        //    if (!CheckActiveExists())
        //        return;
        //    ClearEditSection();
        //}
        //private ActiveSheet ActivateSheet(Guid sheetId)
        //{
        //    var sheet = new ActiveSheet() { Id = Guid.NewGuid(), SheetId = sheetId };
        //    Context.Set<ActiveSheet>().Add(sheet);
        //    Context.SaveChangesAndDetach();
        //    return sheet;
        //}
        private Sheet CreateSheet()
        {
            var sheet = new Sheet()
            {
                Id = Guid.NewGuid(),
                Name = "Новое расписание",
                DateStart = DateTime.Today,
                DateEnd = DateTime.Today.AddDays(5),
                IsEven = false,
                IsReplaced = false
            };

            Context.AddEntity<Sheet>(sheet);
            Context.SaveChangesAndDetach();
            return sheet;
        }

        private EditLesson CreateEmptyLesson(Guid groupId, WeekDays weekday, int orderNumber)
        {
            var lessonData = new LessonData()
            {
                Id = Guid.NewGuid()
            };
            Context.Set<LessonData>().Add(lessonData);
            Context.SaveChangesAndDetach();

            var sheet = Context.Set<Sheet>().AsNoTracking().FirstOrDefault();
            if (sheet == null)
                return null;

            var id = Guid.NewGuid();
            var editLesson = new EditLesson()
            {
                Id = id,
                LessonDataId = lessonData.Id,
                SheetId = sheet.Id,
                GroupId = groupId,
                WeekDayIndex = weekday,
                OrderNumber = orderNumber
            };
            Context.Set<EditLesson>().Add(editLesson);
            Context.SaveChangesAndDetach();


            return Context.Set<EditLesson>().AsNoTracking()
                .Include(l => l.Group).AsNoTracking()
                .Include(l => l.LessonData).AsNoTracking().FirstOrDefault(l=>l.Id == id);
        }
    }
}
