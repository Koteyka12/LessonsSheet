using LessonsSheet.Context.Interfaces;
using LessonsSheet.Entities;
using LessonsSheet.Entities.Main;
using LessonsSheet.Entities.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LessonsSheet.Context
{
    /// <summary>
    /// Represent the database base structure
    /// </summary>
    public class BaseContext : DbContext, IContext
    {
        protected string mConnectionString = null;

        protected BaseContext(string connectionString)
        {
            mConnectionString = connectionString;
        }

        #region Entities
        public DbSet<Group> Groups { get; set; }
        public DbSet<Discipline> Disciplines { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Cabinet> Cabinets { get; set; }

        //public DbSet<ActiveSheet> ActiveSheets { get; set; }
        public DbSet<EditLesson> EditLessons { get; set; }
        public DbSet<EditCloven> EditClovens { get; set; }
        public DbSet<EditReplace> EditReplaces { get; set; }
        public DbSet<LessonData> LessonData { get; set; }

        public DbSet<Sheet> Sheets { get; set; }
        //public DbSet<Lesson> Lessons { get; set; }
        //public DbSet<Cloven> Clovens { get; set; }
        //public DbSet<Replace> Replaces { get; set; }
        #endregion

        public virtual T GetEntity<T>(Guid id) where T : BaseEntity
        {
            try
            {
                return Set<T>().Find(id);//FirstOrDefault(entity => entity.Id == id);
            }
            catch(Exception e)
            {
                throw new Exception($"Ошибка в ходе получения сущности по ID ({e.Message})");
            }
        }

        public virtual IQueryable<T> GetAllEntities<T>(bool tracking = false) where T : BaseEntity
        {
            try
            {
                return tracking ? Set<T>() : Set<T>().AsNoTracking();
            }
            catch (Exception e)
            {
                throw new Exception($"Ошибка в ходе получения сущностей ({e.Message})");
            }
        }

        public virtual void AddEntity<T>(T entity) where T : BaseEntity
        {
            try
            {
                Set<T>().Add(entity); //Add(entity);
            }
            catch (Exception e)
            {
                throw new Exception($"Ошибка в ходе добавления сущности ({e.Message})");
            }
        }

        public virtual void AddRangeEntities<T>(IEnumerable<T> entities) where T : BaseEntity
        {
            try
            {
                Set<T>().AddRange(entities);
            }
            catch (Exception e)
            {
                throw new Exception($"Ошибка в ходе добавления сущностей ({e.Message})");
            }
        }

        public virtual void UpdateEntity<T>(T entity) where T : BaseEntity
        {
            try
            {
                Set<T>().Update(entity); //Add(entity);
            }
            catch (Exception e)
            {
                throw new Exception($"Ошибка в ходе обновления сущности ({e.Message})");
            }
        }

        public virtual bool RemoveEntity<T>(Guid id) where T : BaseEntity
        {
            try
            {
                var entityToRemove = GetEntity<T>(id); //FirstOrDefault(entity => entity.Id == id);
                if (entityToRemove != null)
                {
                    Set<T>().Remove(entityToRemove);
                    return true;
                }
                else
                    return false;
            }
            catch (Exception e)
            {
                throw new Exception($"Ошибка в ходе удаления сущности по ID ({e.Message})");
            }
        }

        public virtual void RemoveEntity<T>(T entity) where T : BaseEntity
        {
            try
            {
                Set<T>().Remove(entity);
            }
            catch (Exception e)
            {
                throw new Exception($"Ошибка в ходе удаления сущности по ID ({e.Message})");
            }
        }

        public virtual void Clear<T>() where T : BaseEntity
        {
            try
            {
                Set<T>().RemoveRange(Set<T>());
            }
            catch (Exception e)
            {
                throw new Exception($"Ошибка в ходе очистки таблицы ({e.Message})");
            }
        }

        public bool HasChanges()
        {
            var entries = ChangeTracker.Entries().Where(entry => entry.State.HasFlag(EntityState.Added) 
            || entry.State.HasFlag(EntityState.Deleted)
            || entry.State.HasFlag(EntityState.Modified));

            return entries.Any();
        }

        public void SaveChangesAndDetach()
        {
            SaveChanges();
            DetachAll();
        }

        public void DetachAll()
        {
            var entries = ChangeTracker.Entries().ToList();
            foreach (var entry in entries)
            {
                entry.State = EntityState.Detached;
            }
        }
    }
}
