using LessonsSheet.Settings.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace LessonsSheet.ViewModel.Base
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        protected readonly ISettingsManager mSettingsManager;

        /// <summary> Делегат для вызова модальных окон по запросу View Model </summary>
        public delegate void ModalWindowsHandler();

        public BaseViewModel(ISettingsManager settingsManager)
        {
            mSettingsManager = settingsManager;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
