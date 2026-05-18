using LessonsSheet.Common.Extensions;
using LessonsSheet.Entities;
using LessonsSheet.Workers.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace LessonsSheet.Collections
{
    public class EntityCollection<T> : IEntityCollection
        where T : BaseEntity
    {
        private readonly IDataExtractionWorker mDataExtractionWorker;
        private readonly string mTitleColumnName;

        private PropertyInfo mTitleProperty;
        private PropertyInfo TitleProperty 
        { 
            get { return mTitleProperty ??= typeof(T).GetProperties().FirstOrDefault(property => property.Name == mTitleColumnName); } 
        }

        public EntityCollection(IDataExtractionWorker dataExtractionWorker, string linkedProperty, string titleColumnName)
        {
            mDataExtractionWorker = dataExtractionWorker;
            mTitleColumnName = titleColumnName;
            LinkedProperty = linkedProperty;
            EntityType = typeof(T);
            Items = new ObservableCollection<T>();
        }
        public EntityCollection(IDataExtractionWorker dataExtractionWorker, string linkedProperty, string titleColumnName, IEnumerable<T> collection)
        {
            mDataExtractionWorker = dataExtractionWorker;
            mTitleColumnName = titleColumnName;
            LinkedProperty = linkedProperty;
            EntityType = typeof(T);
            Items = new ObservableCollection<T>(collection);
        }
        public EntityCollection(IDataExtractionWorker dataExtractionWorker, string linkedProperty, string titleColumnName, List<T> list)
        {
            mDataExtractionWorker = dataExtractionWorker;
            mTitleColumnName = titleColumnName;
            LinkedProperty = linkedProperty;
            EntityType = typeof(T);
            Items = new ObservableCollection<T>(list);
        }

        public Type EntityType { get; }

        public ObservableCollection<T> Items { get; set; }

        public string LinkedProperty { get; }


        public void Reload()
            => Items = new ObservableCollection<T>(mDataExtractionWorker?.GetContext<T>());
        public void AddItem(string itemTitle)
        {
            var newItem = Activator.CreateInstance(EntityType) as T;
            newItem.Id = Guid.NewGuid();

            var titleProperty = TitleProperty;
            if (titleProperty == null)
                return;

            titleProperty.SetValue(newItem, itemTitle);
            mDataExtractionWorker.AddItemToContext<T>(newItem); 
            Items.Insert(0, newItem);
        }

        public void RemoveItem(Guid id)
        {
            mDataExtractionWorker.RemoveItemFromContext<T>(id);
            var item = Items.First(item => item.Id == id);
            if (item != null)
                Items.Remove(item);
        }

        public bool IsItemTitleValid(string title, out string invalidMessage)
        {
            invalidMessage = "";
            if(!title.HasValue())
            {
                invalidMessage = "Для добавления элемента следует указать его значение.";
                return false;
            }

            var titleProperty = TitleProperty;
            if (titleProperty == null)
                throw new Exception("Ошибка определения свойства названия.");

            foreach (var item in Items)
            {
                var itemTitleValue = titleProperty.GetValue(item) as string;
                if(title == itemTitleValue)
                {
                    invalidMessage = $"Элемент со значением {itemTitleValue} уже существует.\nНовый элемент должен иметь уникальное значение.";
                    return false;
                }
            }
            return true;
        }

        public bool IsValidToSave(out string invalidMessage)
        {
            invalidMessage = "";
            var titleProperty = TitleProperty;
            if (titleProperty == null)
                throw new Exception("Ошибка определения свойства названия.");

            var values = new List<string>();
            foreach (var item in Items)
            {
                var itemTitleValue = titleProperty.GetValue(item) as string;
                values.Add(itemTitleValue);
            }

            if(values.Any(value => !value.HasValue()))
            {
                invalidMessage = "Обнаружены пустые значения.\nВ списке не должно быть элементов с пустым определяющим названием.";
                return false;
            }

            if (values.GroupBy(value => value).Any(group => group.Count() > 1))
            {
                invalidMessage = "Обнаружены повторения.\nВсе определяющие названия в списке должны быть уникальными.";
                return false;
            }

            return true;
        }
    }
}
