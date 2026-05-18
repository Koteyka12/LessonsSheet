using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.View.Interfaces
{
    public interface IMainWindowPage
    {
        /// <summary> 
        /// Вызывается перед тем, как произойдет навигация на другую страницу. Проверяет сохранение данных, производит 
        /// очистки и т.п. 
        /// </summary>
        /// <returns>True, если подготовка успешна и можно выполнять навигацию. False, если навигацию нужно отменить</returns>
        bool PrepareForNavigating();

        /// <summary>
        /// Должен вызываться в момент перехода на страницу для перезагрузки данных
        /// </summary>
        void OnLoad();
    }
}
