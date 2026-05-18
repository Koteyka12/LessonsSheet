using LessonsSheet.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LessonsSheet.Context.Interfaces
{
    /// <summary> Управляет операциями с данными из базы данных </summary>
    public interface IContext : IDisposable
    {
        /// <summary> Получить сущность из контекста </summary>
        T GetEntity<T>(Guid id) where T : BaseEntity;

        /// <summary> Получить все сущности из контекста </summary>
        IQueryable<T> GetAllEntities<T>(bool tracking = false) where T : BaseEntity;

        /// <summary> Добавить новую сущность </summary>
        void AddEntity<T>(T entity) where T : BaseEntity;

        /// <summary> Добавить новые сущности </summary>
        void AddRangeEntities<T>(IEnumerable<T> entities) where T : BaseEntity;

        /// <summary> Удаление сущности по ID </summary>
        void RemoveEntity<T>(T entity) where T : BaseEntity;

        /// <summary> Удалить выбранную сущность </summary>
        /// <returns>True: сущность найдена и удалена; False: сущность не была найдена</returns>
        bool RemoveEntity<T>(Guid id) where T : BaseEntity;

        /// <summary> Обновить сущность </summary>
        void UpdateEntity<T>(T entity) where T : BaseEntity;

        void Clear<T>() where T : BaseEntity;

        /// <summary> Выбирает таблицу базы данных. 
        /// ВНИМАНИЕ! Использовать только в случаях, когда не хватает функционала предписанных инструкций
        /// (например, при надобности функции Include())</summary>
        /// <typeparam name="TEntity">Класс сущности</typeparam>
        DbSet<TEntity> Set<TEntity>() where TEntity : class;

        /// <summary>
        /// Проверяет контекст на наличие изменений
        /// </summary>
        /// <returns>true, если было произведено добавление, удаление или редактирование; иначе false</returns>
        bool HasChanges();

        /// <summary> Подтвердить все изменения в контексте и принять их в базе данных </summary>
        int SaveChanges();

        /// <summary> Подтвердить все изменения в контексте и принять их в базе данных. Отслеживаемые записи будут отсоединены </summary>
        void SaveChangesAndDetach();

        /// <summary> Отсоединить все отслеживаемые записи </summary>
        void DetachAll();
    }
}
