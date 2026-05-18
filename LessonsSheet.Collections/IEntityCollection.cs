using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace LessonsSheet.Collections
{
    /// <summary> Коллекция сущностей </summary>
    public interface IEntityCollection
    {
        /// <summary> Тип хранимой сущности </summary>
        Type EntityType { get; }

        string LinkedProperty { get; }

        /// <summary> Перезагружает данные коллекции </summary>
        void Reload();

        /// <summary> Добавить экземпляр сущности </summary>
        void AddItem(string itemTitle);

        /// <summary> Добавить экземпляр сущности </summary>
        void RemoveItem(Guid id);

        /// <summary>
        /// Проверяет, может ли указанное название использоваться для создание нового элемента
        /// </summary>
        /// <param name="title">Название</param>
        /// <param name="invalidMessage">Сообщение с описанием причины отказа</param>
        bool IsItemTitleValid(string title, out string invalidMessage);

        /// <summary>
        /// Проверяет, можно ли сохранить коллекцию в текущем виде
        /// </summary>
        /// <param name="invalidMessage">Сообщение с описанием причины отказа</param>
        bool IsValidToSave(out string invalidMessage);
    }
}
