using LessonsSheet.Common.Enums;
using LessonsSheet.Common.Extensions;
using LessonsSheet.Dto;
using LessonsSheet.Settings.Interfaces;
using LessonsSheet.Settings.KeysDicts;
using LessonsSheet.View.ModalWindows;
using LessonsSheet.ViewModel.Base;
using LessonsSheet.Workers.Interfaces;
using LessonsSheet.Styling.Style.LessonDataGrid;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Controls;
using System.Windows;
using LessonsSheet.Styling.CustomElements;
using LessonsSheet.Entities;
using System.Linq;
using AutoMapper;
using System.Windows.Media;
using System.Windows.Documents;
using System.Printing;
using LessonsSheet.Dto.Settings;
using LessonsSheet.ViewModel.ModalWindows.Service;
using LessonsSheet.ViewModel.Utility;

namespace LessonsSheet.ViewModel.ModalWindows
{
    public class SettingsModalWindowViewModel : BaseViewModel
    {
        ISettingsManager mSettingsManager;
        public SettingsModalWindowViewModel(ISettingsManager settingsManager)
            : base(settingsManager)
        {
            mSettingsManager = settingsManager;
            OnLoad();
        }

        #region Property
        private ObservableCollection<SettingsGroup> mSettingsGroups;
        public ObservableCollection<SettingsGroup> SettingsGroups { get { return mSettingsGroups; } set { mSettingsGroups = value; OnPropertyChanged("SettingsGroups"); } }
        #endregion
        #region Command
        private RelayCommand mSaveSettingsCommand;
        public RelayCommand SaveSettingsCommand
        {
            get
            {
                return mSaveSettingsCommand ??= new RelayCommand(obj =>
                {
                    mSettingsManager.SaveSettings(SettingsGroups.ToList());
                });
            }
        }
        #endregion
        private void OnLoad()
        {
            SettingsGroups = new ObservableCollection<SettingsGroup> (mSettingsManager.GetAllSettings());
        }
    }
}
