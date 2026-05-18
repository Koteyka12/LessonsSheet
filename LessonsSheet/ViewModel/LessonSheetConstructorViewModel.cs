using LessonsSheet.Common.Enums;
using LessonsSheet.Common.Extensions;
using LessonsSheet.DependencyInjection;
using LessonsSheet.Dto;
using LessonsSheet.Settings.Interfaces;
using LessonsSheet.Settings.KeysDicts;
using LessonsSheet.View.ModalWindows;
using LessonsSheet.ViewModel.Base;
using LessonsSheet.ViewModel.ModalWindows.Service;
using LessonsSheet.ViewModel.Utility;
using LessonsSheet.Workers.Interfaces;
//using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Printing;
using System.Windows;
using System.Windows.Media;
using System.Windows.Forms;
using LessonsSheet.Dto.StorageDtos;

namespace LessonsSheet.ViewModel
{
    public class LessonSheetConstructorViewModel : BaseViewModel
    {
        private readonly IConstructorWorker mConstructorWorker;
        private readonly IDataExtractionWorker mDataExtractionWorker;
        private readonly ISheetLoader mSheetLoader;
        private readonly ISiteWorker mSiteWorker;

        private FullSheet mFullSheetWindow;

        #region События
        /// <summary> Запрос на отображение окна "обзорщика данных" </summary>
        public event ModalWindowsHandler RequestDataViewerWindow;
        #endregion

        public LessonSheetConstructorViewModel(ISettingsManager settingsManager,
            IConstructorWorker constructorWorker,
            IDataExtractionWorker dataExtractionWorker,
            ISheetLoader sheetLoader,
            ISiteWorker siteWorker)
            : base(settingsManager)
        {
            mConstructorWorker = constructorWorker;
            mDataExtractionWorker = dataExtractionWorker;
            mSheetLoader = sheetLoader;
            mSiteWorker = siteWorker;

            // test
            //int x = (int)mSettingsManager.ConstructorSettingsGet<long>("lessonsPerDay");

            SheetInfo = mSheetLoader.OpenLocalSheet();

            OnLoad();
        }

        #region Commands
        //private RelayCommand mOpenSheetFileCommand;
        //public RelayCommand OpenSheetFileCommand
        //{
        //    get
        //    {
        //        return mOpenSheetFileCommand ??= new RelayCommand(obj =>
        //        {
        //            ReadSheetFromFile();
        //        });
        //    }
        //}

        //private RelayCommand mSaveSheetFileCommand;
        //public RelayCommand SaveSheetFileCommand
        //{
        //    get
        //    {
        //        return mSaveSheetFileCommand ??= new RelayCommand(obj =>
        //        {
        //            WriteSheetToFile();
        //        });
        //    }
        //}

        private RelayCommand mUpdateSheetInfoCommand;
        public RelayCommand UpdateSheetInfoCommand
        {
            get
            {
                return mUpdateSheetInfoCommand ??= new RelayCommand(obj =>
                {
                    UpdateSheetInfo();
                });
            }
        }

        private RelayCommand mChangeLessonValueCommand;
        public RelayCommand ChangeLessonValueCommand
        {
            get
            {
                return mChangeLessonValueCommand ??= new RelayCommand(obj =>
                {
                    ChangeLessonValue(obj);
                });
            }
        }


        private RelayCommand mCleanLessonValueCommand;
        public RelayCommand CleanLessonValueCommand
        {
            get
            {
                return mCleanLessonValueCommand ??= new RelayCommand(obj =>
                {
                    CleanLesson((Guid)obj);
                });
            }
        }

        private RelayCommand mSplitLessonCommand;
        public RelayCommand SplitLessonCommand
        {
            get
            {
                return mSplitLessonCommand ??= new RelayCommand(obj =>
                {
                    SplitLesson((Guid)obj);
                });
            }
        }


        private RelayCommand mCheckDataCommand;
        public RelayCommand CheckDataCommand
        {
            get
            {
                return mCheckDataCommand ??= new RelayCommand(obj =>
                {
                    UpdateNotifications();
                });
            }
        }

        //private RelayCommand mOpenSheetManagerModalWindowCommand;
        //public RelayCommand OpenSheetManagerModalWindowCommand
        //{
        //    get
        //    {
        //        return mOpenSheetManagerModalWindowCommand ??= new RelayCommand(obj =>
        //        {
        //            //UseSheetManagerWindow();
        //        });
        //    }
        //}

        private RelayCommand mOpenFullSheetCommand;
        public RelayCommand OpenFullSheetWindowCommand
        {
            get
            {
                return mOpenFullSheetCommand ??= new RelayCommand(obj =>
                {
                    LoadFullSheetWindow();
                });
            }
        }

        private RelayCommand mUploadSheetCommand;
        public RelayCommand UploadSheetCommand
        {
            get
            {
                return mUploadSheetCommand ??= new RelayCommand(obj =>
                {
                    UploadSheet();
                });
            }
        }
        #endregion

        #region Properties
        #region Sheed Data
        private SheetInfoDto mSheetInfoDto;
        public SheetInfoDto SheetInfo
        {
            get { return mSheetInfoDto; }
            set { mSheetInfoDto = value; OnPropertyChanged("SheedInfo"); }
        }
        #endregion

        #region Коллекции значений
        private ObservableCollection<string> mDisciplinesCollection = new ObservableCollection<string>();
        public ObservableCollection<string> DisciplinesCollection
        {
            get { return mDisciplinesCollection; }
            set { mDisciplinesCollection = value; OnPropertyChanged("DisciplinesCollection"); }
        }

        private ObservableCollection<string> mTeachersCollection = new ObservableCollection<string>();
        public ObservableCollection<string> TeachersCollection
        {
            get { return mTeachersCollection; }
            set { mTeachersCollection = value; OnPropertyChanged("TeachersCollection"); }
        }

        private ObservableCollection<string> mCabinetsCollection = new ObservableCollection<string>();
        public ObservableCollection<string> CabinetsCollection
        {
            get { return mCabinetsCollection; }
            set { mCabinetsCollection = value; OnPropertyChanged("CabinetsCollection"); }
        }
        #endregion

        #region Дни недели
        private ObservableCollection<LessonDto> mMondayLessons;
        public ObservableCollection<LessonDto> MondayLessons
        {
            get { return mMondayLessons; }
            private set
            {
                mMondayLessons = value;
                OnPropertyChanged("MondayLessons");
            }
        }

        private ObservableCollection<LessonDto> mTuesdayLessons;
        public ObservableCollection<LessonDto> TuesdayLessons
        {
            get { return mTuesdayLessons; }
            private set
            {
                mTuesdayLessons = value;
                OnPropertyChanged("TuesdayLessons");
            }
        }

        private ObservableCollection<LessonDto> mWednesdayLessons;
        public ObservableCollection<LessonDto> WednesdayLessons
        {
            get { return mWednesdayLessons; }
            private set
            {
                mWednesdayLessons = value;
                OnPropertyChanged("WednesdayLessons");
            }
        }

        private ObservableCollection<LessonDto> mThursdayLessons;
        public ObservableCollection<LessonDto> ThursdayLessons
        {
            get { return mThursdayLessons; }
            private set
            {
                mThursdayLessons = value;
                OnPropertyChanged("ThursdayLessons");
            }
        }

        private ObservableCollection<LessonDto> mFridayLessons;
        public ObservableCollection<LessonDto> FridayLessons
        {
            get { return mFridayLessons; }
            private set
            {
                mFridayLessons = value;
                OnPropertyChanged("FridayLessons");
            }
        }
        #endregion

        private ObservableCollection<string> mGroupsShortNames;
        public ObservableCollection<string> GroupsShortNames
        {
            get { return mGroupsShortNames; }
            private set { mGroupsShortNames = value; OnPropertyChanged("GroupsShortNames"); }
        }

        private string mCurrentGroupShortName;
        public string CurrentGroupShortName
        {
            get { return mCurrentGroupShortName; }
            set
            {
                mCurrentGroupShortName = value;
                OnGroupChanged();
                OnPropertyChanged("CurrentGroupShortName");
            }
        }

        private ObservableCollection<NotificationDto> mNotifications = new ObservableCollection<NotificationDto>();
        public ObservableCollection<NotificationDto> Notifications
        {
            get { return mNotifications; }
            private set { mNotifications = value; OnPropertyChanged("Notifications"); }
        }

        #region Дополнительные настройки (чекбоксы)
        private bool mOnlyGroupsTeacher = false;
        public bool OnlyGroupsTeacher
        {
            get { return mOnlyGroupsTeacher; }
            set { mOnlyGroupsTeacher = value; OnPropertyChanged("OnlyGroupsTeacher"); }
        }

        private bool mAvoidCollisions = false;
        public bool AvoidCollisions
        {
            get { return mAvoidCollisions; }
            set { mAvoidCollisions = value; OnPropertyChanged("AvoidCollisions"); }
        }
        #endregion

        private bool mReplaceModeEnabled;
        public bool ReplaceModeEnabled
        {
            get { return mReplaceModeEnabled; }
            set { mReplaceModeEnabled = value; OnPropertyChanged("ReplaceModeEnabled"); }
        }
        #endregion

        public void WriteSheetToFile()
        {
            var filedata = mSheetLoader.WriteSheetToFile();
            
            string testname = "Sheet Name";
            using(var fbd = new FolderBrowserDialog())
            {
                DialogResult result = fbd.ShowDialog();
                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    var filestream = File.Create($"{fbd.SelectedPath}\\{testname}.sheetdata");
                    filestream.Write(filedata);
                }
            }
        }
               

        public void ReadSheetFromFile()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Sheet Data (*.sheetdata)|*.sheetdata";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                var filedata = File.ReadAllBytes(ofd.FileName);
                mSheetLoader.ReadSheetFromFile(filedata);
                LoadDays();
            }
        }
                
        private void UpdateSheetInfo()
        {
            mSheetLoader.UpdateSheetData(SheetInfo);
        }

        private void UpdateNotifications()
        {
            Notifications.Clear();
            var collisions = mConstructorWorker.CheckGroupData(CurrentGroupShortName);
            if(collisions != null && collisions.Any())
            foreach(var collision in collisions)
            {
                Notifications.Add(collision);
            }
        }

        private void LoadDays()
        {
            int lessonsPerDay = (int)mSettingsManager.ConstructorSettingsGet<long>(ConstructorSettingsKeys.LessonsPerDay);
            //if (!int.TryParse(mSettingsManager.ConstructorSettingsGet(ConstructorSettingsKeys.LessonsPerDay), out int lessonsPerDay))
            //    throw new Exception("Не удалось извлечь из настроек количество уроков в день");

            if (mCurrentGroupShortName.HasValue())
            {
                //MondayLessons = mConstructorWorker.LoadDay(WeekDays.Monday, lessonsPerDay, mCurrentGroupShortName);
                //TuesdayLessons = mConstructorWorker.LoadDay(WeekDays.Tuesday, lessonsPerDay, mCurrentGroupShortName);
                //WednesdayLessons = mConstructorWorker.LoadDay(WeekDays.Wednesday, lessonsPerDay, mCurrentGroupShortName);
                //ThursdayLessons = mConstructorWorker.LoadDay(WeekDays.Thursday, lessonsPerDay, mCurrentGroupShortName);
                //FridayLessons = mConstructorWorker.LoadDay(WeekDays.Friday, lessonsPerDay, mCurrentGroupShortName);
                MondayLessons = new ObservableCollection<LessonDto>(mSheetLoader.GetLessonDtos(WeekDays.Monday, lessonsPerDay, mCurrentGroupShortName));
                TuesdayLessons = new ObservableCollection<LessonDto>(mSheetLoader.GetLessonDtos(WeekDays.Tuesday, lessonsPerDay, mCurrentGroupShortName));
                WednesdayLessons = new ObservableCollection<LessonDto>(mSheetLoader.GetLessonDtos(WeekDays.Wednesday, lessonsPerDay, mCurrentGroupShortName));
                ThursdayLessons = new ObservableCollection<LessonDto>(mSheetLoader.GetLessonDtos(WeekDays.Thursday, lessonsPerDay, mCurrentGroupShortName));
                FridayLessons = new ObservableCollection<LessonDto>(mSheetLoader.GetLessonDtos(WeekDays.Friday, lessonsPerDay, mCurrentGroupShortName));
            }
        }

        private void CleanLesson(Guid lessonId)
        {
            mConstructorWorker.CleanLesson(lessonId);
        }

        private void SplitLesson(Guid lessonId)
        {
            mConstructorWorker.SplitLesson(lessonId);
        }

        private void MergeLesson(Guid lessonId)
        {
            mConstructorWorker.MergeLesson(lessonId);
        }

        private void ChangeLessonValue(object obj)
        {
            var changingValueData = obj as ValueChangingDto;
            if (ReplaceModeEnabled)
            {
                //mConstructorWorker.SetReplaceToLesson(changingValueData);
            }
            else
                mConstructorWorker.SetValueInLesson(changingValueData);
            var weekday = mConstructorWorker.GetLessonDay(changingValueData.LessonId);
            int lessonsPerDay = (int)mSettingsManager.ConstructorSettingsGet<long>(ConstructorSettingsKeys.LessonsPerDay);
            //if (!int.TryParse(mSettingsManager.ConstructorSettingsGet(ConstructorSettingsKeys.LessonsPerDay), out int lessonsPerDay))
            //    throw new Exception("Не удалось извлечь из настроек количество уроков в день");
            var col = GetLessonsDayCollection(weekday);
            col.Clear();
            foreach(var dto in mSheetLoader.GetLessonDtos(weekday, lessonsPerDay, CurrentGroupShortName))
            {
                col.Add(dto);
            }

            // Проверка
            var collisions = mConstructorWorker.CheckLessonCollisions(changingValueData.LessonId, null);
            foreach (var collision in collisions)
                Notifications.Add(collision);
        }

        private ObservableCollection<LessonDto> GetLessonsDayCollection(WeekDays weekDay)
        {
            ObservableCollection<LessonDto> collection = null;
            switch (weekDay)
            {
                case WeekDays.Monday:
                    collection = MondayLessons;
                    break;
                case WeekDays.Tuesday:
                    collection = TuesdayLessons;
                    break;
                case WeekDays.Wednesday:
                    collection = WednesdayLessons;
                    break;
                case WeekDays.Thursday:
                    collection = ThursdayLessons;
                    break;
                case WeekDays.Friday:
                    collection = FridayLessons;
                    break;
            }
            return collection;
        }

        //private void UseSheetManagerWindow()
        //{
        //    var isAppReadyToWork = DIContainer.Resolve<IModalWindowService>().OpenModalDialog<SheetManagerModalWindow>();
        //    if (isAppReadyToWork != true)
        //        Application.Current.Shutdown();
        //}

        private void LoadFullSheetWindow()
        {
            mFullSheetWindow = DIContainer.Resolve<IModalWindowService>().OpenModal<FullSheet>();
        }

        /// <summary> Действия при смене группы в конструкторе </summary>
        private void OnGroupChanged()
        {
            LoadDays();
            UpdateNotifications();
        }

        private void DaysChanged()
        {
            OnPropertyChanged("MondayLessons");
            OnPropertyChanged("TuesdayLessons");
            OnPropertyChanged("WednesdayLessons");
            OnPropertyChanged("ThursdayLessons");
            OnPropertyChanged("FridayLessons");
        }

        private void UploadSheet()
        {
            mSiteWorker.UploadSheet();
        }

        /// <summary> Действия при загрузке страницы </summary>
        public void OnLoad()
        {
            DisciplinesCollection = mDataExtractionWorker.GetAllDisciplinesDesignations();
            TeachersCollection = mDataExtractionWorker.GetAllTeachersDesignations();
            CabinetsCollection = mDataExtractionWorker.GetAllCabinetsDesignations();

            GroupsShortNames = mDataExtractionWorker.GetAllGroupsDesignations();
            CurrentGroupShortName = null;
            //LoadDays(); // не нужен, поскольку вызывается в сеттере CurrentGroupShortName

            //if (!mSheetLoader.CheckActiveExists())
            //    UseSheetManagerWindow();

            int lessonsPerDay = (int)mSettingsManager.ConstructorSettingsGet<long>(ConstructorSettingsKeys.LessonsPerDay);
            //if (int.TryParse(mSettingsManager.ConstructorSettingsGet(ConstructorSettingsKeys.LessonsPerDay), out int lessonsPerDay))
            //    mSheetLoader.SetEmptyLessons(lessonsPerDay);
        }

        /// <summary> Действия перед переходом на другую страницу </summary>
        public bool PrepareForNavigating()
        {
            return true;
        }
    }
}
