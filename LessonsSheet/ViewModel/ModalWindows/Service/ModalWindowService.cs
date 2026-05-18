using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace LessonsSheet.ViewModel.ModalWindows.Service
{
    public class ModalWindowService : IModalWindowService
    {
        private Window mHostWindow;

        public void SetHostWindow(Window hostWindow)
            => mHostWindow = hostWindow;

        public T OpenModal<T>() where T : Window
        {
            var modalWindow = (T)Activator.CreateInstance(typeof(T));
            modalWindow.Owner = mHostWindow;
            modalWindow.Show();
            return modalWindow;
        }

        public bool? OpenModalDialog<T>() where T : Window
        {
            var modalWindow = (T)Activator.CreateInstance(typeof(T));
            //modalWindow.Owner = mHostWindow;
            return modalWindow.ShowDialog();
        }
    }
}
