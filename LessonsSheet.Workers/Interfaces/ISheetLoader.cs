using LessonsSheet.Common.Enums;
using LessonsSheet.Dto;
using LessonsSheet.Dto.StorageDtos;
using LessonsSheet.Entities.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Workers.Interfaces
{
    public interface ISheetLoader
    {
        ///// <summary> Проверяет, есть ли активное в конструкторе расписание на данный момент </summary>
        //bool CheckActiveExists();

        //bool CheckDictionaryComplete(Guid sheetId);

        //void CompleteDictionaries(Guid sheetId);

        /// <summary> Создаёт новое расписание и очищает зону редактирования </summary>
        /// <returns> Новый Id активного расписания </returns>
        Sheet CreateNewSheet();

        IEnumerable<LessonDto> GetLessonDtos(WeekDays weekDay, int maxPerDay);
        IEnumerable<LessonDto> GetLessonDtos(WeekDays weekDay, int maxPerDay, string groupName);

        /// <summary> Возвращает список сохраненных расписаний </summary>
        IEnumerable<SheetInfoDto> GetSheetsList();

        //void OpenExisting(Guid sheetId);

        SheetInfoDto OpenLocalSheet();

        void ReadSheetFromFile(byte[] filedata);

        //void SaveSheet();

        void SetEmptyLessons(int maxPerDay);

        void UpdateSheetData(SheetInfoDto dto);

        byte[] WriteSheetToFile();
    }
}
