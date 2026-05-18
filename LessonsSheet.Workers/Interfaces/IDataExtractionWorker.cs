using LessonsSheet.Dto.DataViewDto.Abstraction;
using LessonsSheet.Entities;
using LessonsSheet.Entities.Dictionaries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LessonsSheet.Workers.Interfaces
{
    /// <summary>
    /// Предоставляет общие данные из базы данных в различных интерпретациях
    /// </summary>
    public interface IDataExtractionWorker
    {
        /// <summary>
        /// Проверяет, было ли произведено изменение данных
        /// </summary>
        bool DirtyCheck();

        /// <summary>
        /// Возвращает список обозначений всех групп
        /// </summary>
        ObservableCollection<string> GetAllGroupsDesignations();

        /// <summary>
        /// Возвращает список обозначений всех дисциплин
        /// </summary>
        ObservableCollection<string> GetAllDisciplinesDesignations();

        /// <summary>
        /// Возвращает список обозначений всех преподавателей
        /// </summary>
        ObservableCollection<string> GetAllTeachersDesignations();

        /// <summary>
        /// Возвращает список обозначений всех кабинетов
        /// </summary>
        ObservableCollection<string> GetAllCabinetsDesignations();

        /// <summary>
        /// Возвращает набор сущностей
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        DbSet<T> GetContext<T>() where T : BaseEntity;

        IEnumerable<T> GetContextReadonly<T>() where T : BaseEntity;

        IEnumerable<TDto> GetContextReadonly<T, TDto>()
            where T : BaseEntity
            where TDto : ViewDto;

        void AddItemToContext<T>(T entity) where T : BaseEntity;

        void RemoveItemFromContext<T>(Guid id) where T : BaseEntity;
    }
}
