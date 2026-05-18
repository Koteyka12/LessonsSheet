//using LessonsSheet.Dto.StorageDtos;
//using LessonsSheet.Settings.Interfaces;
//using LessonsSheet.View.Interfaces;
//using LessonsSheet.ViewModel.Base;
//using LessonsSheet.ViewModel.Utility;
//using LessonsSheet.Workers.Interfaces;
//using System;
//using System.Collections.ObjectModel;
//using System.Windows;

//namespace LessonsSheet.ViewModel
//{
//    public class SheetManagerModalWindowViewModel : BaseViewModel
//    {
//        private readonly ISheetLoader mSheetLoader;
//        public SheetManagerModalWindowViewModel(ISettingsManager settingsManager,
//            ISheetLoader sheetLoader)
//            : base(settingsManager)
//        {
//            mSheetLoader = sheetLoader;

//            OnLoad();
//        }

//        public IDialogWindow Window { get; set; }

//        #region Properties
//        private ObservableCollection<SheetInfoDto> mSheetList;
//        public ObservableCollection<SheetInfoDto> SheetList
//        {
//            get { return mSheetList; }
//            set { mSheetList = value; OnPropertyChanged("SheetList"); }
//        }

//        private SheetInfoDto mSelectedSheet;
//        public SheetInfoDto SelectedSheet
//        {
//            get { return mSelectedSheet; }
//            set { mSelectedSheet = value; OnPropertyChanged("SelectedSheet"); }
//        }

//        #region Данные для создания нового расписания
//        private string mNewSheetName;
//        public string NewSheetName
//        {
//            get { return mNewSheetName; }
//            set { mNewSheetName = value; OnPropertyChanged("NewSheetName"); }
//        }
//        private DateTime mNewSheetDateStart;
//        public DateTime NewSheetDateStart
//        {
//            get { return mNewSheetDateStart; }
//            set { mNewSheetDateStart = value; OnPropertyChanged("NewSheetDateStart"); }
//        }
//        private DateTime mNewSheetDateEnd;
//        public DateTime NewSheetDateEnd
//        {
//            get { return mNewSheetDateEnd; }
//            set { mNewSheetDateEnd = value; OnPropertyChanged("NewSheetDateEnd"); }
//        }
//        private bool mNewSheetIsEven;
//        public bool NewSheetIsEven
//        {
//            get { return mNewSheetIsEven; }
//            set { mNewSheetIsEven = value; OnPropertyChanged("NewSheetIsEven"); }
//        }
//        #endregion
//        #endregion

//        #region Commands
//        private RelayCommand mCreateNewSheetCommand;
//        public RelayCommand CreateNewSheetCommand
//        {
//            get
//            {
//                return mCreateNewSheetCommand ??= new RelayCommand(obj =>
//                {
//                    CreateNewSheet();
//                });
//            }
//        }
//        private RelayCommand mOpenExistingSheetCommand;
//        public RelayCommand OpenExistingSheetCommand
//        {
//            get
//            {
//                return mOpenExistingSheetCommand ??= new RelayCommand(obj =>
//                {
//                    OpenExistingSheet();
//                });
//            }
//        }
//        private RelayCommand mSaveSheetCommand;
//        public RelayCommand SaveSheetCommand
//        {
//            get
//            {
//                return mSaveSheetCommand ??= new RelayCommand(obj =>
//                {
//                    SaveSheet();
//                });
//            }
//        }
//        #endregion

//        #region CommandMethods
//        private void CreateNewSheet()
//        {
//            if(mSheetLoader.CheckActiveExists())
//            {
//                var result = MessageBox.Show("В конструктор уже загружено другое расписание. " +
//                    "Вам может быть важным проверить, завершено ли редактирование, а также сохранена ли работа." +
//                    "При продолжении, временные данные конструктора будут очищены.\n\nПродолжить?",
//                    "Обнаружено активное расписание", MessageBoxButton.YesNo, MessageBoxImage.Question);
//                if (result != MessageBoxResult.Yes)
//                    return;
//            }
//            var sheetDto = new SheetInfoDto()
//            {
//                Id = Guid.NewGuid(),
//                Name = mNewSheetName,
//                DateStart = mNewSheetDateStart,
//                DateEnd = mNewSheetDateEnd,
//                IsEven = mNewSheetIsEven
//            };
//            mSheetLoader.CreateNewSheet(sheetDto);
//            EndJob();
//        }

//        private void OpenExistingSheet()
//        {
//            if (SelectedSheet == null)
//                return;
//            var sheetId = SelectedSheet.SheetId;
//            if (!mSheetLoader.CheckDictionaryComplete(sheetId))
//            {
//                var result = MessageBox.Show("В выбранном расписании присутствуют данные, которые не записаны в словарях." +
//                    "Для продолжения эти данные должны быть записаны, программа может сделать это автоматически.\n\nДозаполнить?",
//                    "В словарях отсутствуют необходимые данные", MessageBoxButton.YesNo, MessageBoxImage.Question);
//                if (result != MessageBoxResult.Yes)
//                    return;
//                mSheetLoader.CompleteDictionaries(sheetId);
//            }
//            mSheetLoader.OpenExisting(sheetId);
//            EndJob();
//        }

//        private void SaveSheet()
//        {
//            mSheetLoader.SaveSheet();
//            EndJob();
//        }
//        #endregion

//        public void OnWindowClosing()
//        {
//            Window.DialogResult = mSheetLoader.CheckActiveExists();
//        }

//        private void EndJob()
//        {
//            Window?.Close();
//        }

//        private void OnLoad()
//        {
//            SheetList = new ObservableCollection<SheetInfoDto>(mSheetLoader.GetSheetsList());

//            NewSheetName = "Новое расписание";
//            NewSheetDateStart = DateTime.Today;
//            NewSheetDateEnd = NewSheetDateStart.AddDays(5);
//            NewSheetIsEven = false;
//        }
//    }
//}
