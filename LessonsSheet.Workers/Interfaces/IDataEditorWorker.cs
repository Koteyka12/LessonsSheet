using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Workers.Interfaces
{
    /// <summary>
    /// Класс, ответственный за бизнес-логику, узко связанную с контекстом редактирования данных
    /// </summary>
    public interface IDataEditorWorker
    {
        /// <summary>
        /// Сохраняет результаты редактирования
        /// </summary>
        void SaveEditorContextes();

        /// <summary>
        /// Прекратить отслеживание контекстов
        /// </summary>
        void DetachAll();

        /// <summary>
        /// Проверяет, было ли произведено изменение данных
        /// </summary>
        bool DirtyCheck();
    }
}
