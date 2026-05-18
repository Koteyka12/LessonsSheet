using AutoMapper;
using AutoMapper.QueryableExtensions;
using LessonsSheet.Context.Interfaces;
using LessonsSheet.Dto.DataViewDto.Abstraction;
using LessonsSheet.Entities;
using LessonsSheet.Entities.Dictionaries;
using LessonsSheet.Workers.Base;
using LessonsSheet.Workers.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LessonsSheet.Workers
{
    /// <inheritdoc cref="IDataExtractionWorker"/>
    public class DataExtractionWorker : ContextWorker, IDataExtractionWorker
    {
        private readonly IMapper mMapper;

        public DataExtractionWorker(IContextFactory contextFactory,
            IMapper mapper)
            : base(contextFactory)
        {
            mMapper = mapper;
        }

        #region Коллекции обозначений элементов
        // -----
        // Под обозначением понимается значение, идентифицирующее и визуально представляющее этот элемент
        // (например, фио преподавателя, краткое название группы, и т.п.)
        // -----

        public ObservableCollection<string> GetAllGroupsDesignations()
        {
            var groups = Context.GetAllEntities<Group>().Select(group => group.ShortName);

            return new ObservableCollection<string>(groups);
        }

        public ObservableCollection<string> GetAllDisciplinesDesignations()
        {
            var collection = Context.GetAllEntities<Discipline>(false).Select(discipline => discipline.Name);

            return new ObservableCollection<string>(collection);
        }

        public ObservableCollection<string> GetAllTeachersDesignations()
        {
            var collection = Context.GetAllEntities<Teacher>(false).Select(teacher => teacher.FullName);

            return new ObservableCollection<string>(collection);
        }

        public ObservableCollection<string> GetAllCabinetsDesignations()
        {
            var collection = Context.GetAllEntities<Cabinet>(false).Select(cabinet => cabinet.ShortName);

            return new ObservableCollection<string>(collection);
        }
        #endregion

        #region Сущности контекста
        public DbSet<T> GetContext<T>() where T : BaseEntity
        {
            var context = Context.Set<T>();
            context.Load();
            return context;
        }

        public IEnumerable<T> GetContextReadonly<T>() where T : BaseEntity
        {
            var context = Context.Set<T>().AsNoTracking().AsEnumerable();
            return context;
        }

        public IEnumerable<TDto> GetContextReadonly<T, TDto>() 
            where T : BaseEntity 
            where TDto : ViewDto
        {
            //return Context.Set<T>().AsNoTracking().ToList().AsQueryable().ProjectTo<TDto>(mMapper.ConfigurationProvider).AsEnumerable();
            var items = Context.Set<T>().AsNoTracking().ToList();
            var dtos = new List<TDto>();
            foreach(var item in items)
            {
                var dto = (TDto)Activator.CreateInstance(typeof(TDto));
                
                dtos.Add(mMapper.Map<TDto>(item));
            }
            return dtos;
        }

        public void AddItemToContext<T>(T entity) where T : BaseEntity
        {
            Context.AddEntity<T>(entity);
        }

        public void RemoveItemFromContext<T>(Guid id) where T : BaseEntity
        {
            Context.RemoveEntity<T>(id);
        }
        #endregion

        public bool DirtyCheck()
        {
           return Context.HasChanges();
        }
    }
}
