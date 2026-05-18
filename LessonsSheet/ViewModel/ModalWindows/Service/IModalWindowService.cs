using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace LessonsSheet.ViewModel.ModalWindows.Service
{
    /// <summary>
    /// Сервис, обрабатывающий открытие модальных окон
    /// </summary>
    public interface IModalWindowService
    {
        /// <summary>
        /// Установить окно, к которому будут прикрепляться модальные окна
        /// </summary>
        void SetHostWindow(Window hostWindow);

        /// <summary>
        /// Открывает модальное окно
        /// </summary>
        /// <typeparam name="T">Класс требуемого окна</typeparam>
        T OpenModal<T>() where T : Window;

        bool? OpenModalDialog<T>() where T : Window;
    }
}
