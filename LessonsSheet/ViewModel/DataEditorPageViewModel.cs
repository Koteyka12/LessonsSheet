using LessonsSheet.Collections;
using LessonsSheet.Common.Enums;
using LessonsSheet.Entities;
using LessonsSheet.Entities.Dictionaries;
using LessonsSheet.Settings.Interfaces;
using LessonsSheet.View;
using LessonsSheet.ViewModel.Base;
using LessonsSheet.ViewModel.Utility;
using LessonsSheet.Workers.Interfaces;
using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace LessonsSheet.ViewModel
{
    public class DataEditorPageViewModel : BaseViewModel
    {
        private readonly IDataEditorWorker mDataEditorWorker;
        private readonly IDataExtractionWorker mDataExtractionWorker;

        public DataEditorPageViewModel(ISettingsManager settingsManager,
            IDataEditorWorker dataEditorWorker,
            IDataExtractionWorker dataExtractionWorker)
            : base(settingsManager)
        {
            mDataEditorWorker = dataEditorWorker;
            mDataExtractionWorker = dataExtractionWorker;

            OnLoad();
        }

        #region Properties
        #region Коллекции значений
        private IEntityCollection mCurrentContextCollection;

        private EntityCollection<Group> mGroupsCollection;
        private EntityCollection<Group> GroupsCollection
        {
            get { return mGroupsCollection; }
            set { mGroupsCollection = value; OnPropertyChanged("Groups"); }
        }
        public ObservableCollection<Group> Groups
        {
            get { return GroupsCollection.Items; }
            set { GroupsCollection.Items = value; OnPropertyChanged("Groups"); }
        }

        private EntityCollection<Discipline> mDisciplinesCollection;
        private EntityCollection<Discipline> DisciplinesCollection
        {
            get { return mDisciplinesCollection; }
            set { mDisciplinesCollection = value; OnPropertyChanged("Disciplines"); }
        }
        public ObservableCollection<Discipline> Disciplines
        {
            get { return DisciplinesCollection.Items; }
            set { DisciplinesCollection.Items = value; OnPropertyChanged("Disciplines"); }
        }

        private EntityCollection<Teacher> mTeachersCollection;
        private EntityCollection<Teacher> TeachersCollection
        {
            get { return mTeachersCollection; }
            set { mTeachersCollection = value; OnPropertyChanged("Teachers"); }
        }
        public ObservableCollection<Teacher> Teachers
        {
            get { return TeachersCollection.Items; }
            set { TeachersCollection.Items = value; OnPropertyChanged("Teachers"); }
        }

        private EntityCollection<Cabinet> mCabinetsCollection;
        private EntityCollection<Cabinet> CabinetsCollection
        {
            get { return mCabinetsCollection; }
            set { mCabinetsCollection = value; OnPropertyChanged("Cabinets"); }
        }
        public ObservableCollection<Cabinet> Cabinets
        {
            get { return CabinetsCollection.Items; }
            set { CabinetsCollection.Items = value; OnPropertyChanged("Cabinets"); }
        }
        #endregion

        private int mCurrentDataContext;
        public int CurrentDataContext
        {
            get { return mCurrentDataContext; }
            set 
            {
                CheckUnsavedChanges();
                mCurrentDataContext = value; OnPropertyChanged("CurrentDataContext"); 
            }
        }

        private string mNewItemTitle;
        public string NewItemTitle
        {
            get { return mNewItemTitle; }
            set { mNewItemTitle = value; OnPropertyChanged("NewItemTitle"); }
        }

        public bool IsDirty
        {
            get { return mDataExtractionWorker.DirtyCheck(); }
        }
        #endregion

        #region Commands
        private RelayCommand mChangeCategoryCommand;
        public RelayCommand ChangeCategoryCommand
        {
            get
            {
                return mChangeCategoryCommand ??= new RelayCommand(obj =>
                { 
                    ChangeDataContext((DataContexts)obj);
                });
            }
        }

        private RelayCommand mAddItemCommand;
        public RelayCommand AddItemCommand
        {
            get
            {
                return mAddItemCommand ??= new RelayCommand(obj =>
                {
                    AddNewItem();
                });
            }
        }

        private RelayCommand mRemoveItemCommand;
        public RelayCommand RemoveItemCommand
        {
            get
            {
                return mRemoveItemCommand ??= new RelayCommand(obj =>
                {
                    RemoveItem(obj);
                });
            }
        }

        private RelayCommand mSaveCommand;
        public RelayCommand SaveCommand
        {
            get
            {
                return mSaveCommand ??= new RelayCommand(obj =>
                {
                    SaveContextes();
                },(obj)=>mDataEditorWorker.DirtyCheck());
            }
        }
        private RelayCommand mFocusCommand;
        public RelayCommand FocusCommand
        {
            get
            {
                return mFocusCommand ??= new RelayCommand(obj =>
                {
                    ((DataEditorPage)obj).Focusable = true;
                });
            }
        }
        
        #endregion

        #region Misc
        private bool CheckUnsavedChanges()
        {
            if(mDataEditorWorker.DirtyCheck())
            {
                var result = MessageBox.Show("Имеются несохраненные изменения. При дальнейшем переходе они не будут применены. Вы можете успеть сохранить их сейчас.\n\nСохранить перед переходом?",
                    "Несохраненные данные", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                switch(result)
                {
                    case MessageBoxResult.Yes:
                        SaveContextes();
                        return true;
                    case MessageBoxResult.No:
                        return true;
                }
            }
            return true;
        }

        private void ChangeDataContext(DataContexts contextType)
        {
            switch (contextType)
            {
                case DataContexts.GroupsData:
                    mCurrentContextCollection = GroupsCollection;
                    break;
                case DataContexts.DisciplinesData:
                    mCurrentContextCollection = DisciplinesCollection;
                    break;
                case DataContexts.TeachersData:
                    mCurrentContextCollection = TeachersCollection;
                    break;
                case DataContexts.CabinetsData:
                    mCurrentContextCollection = CabinetsCollection;
                    break;
            }
            mDataEditorWorker.DetachAll();
            mCurrentContextCollection.Reload();                             // обновление данных модели
            OnPropertyChanged(mCurrentContextCollection.LinkedProperty);    // обновление данных представления
        }

        private void AddNewItem()
        {
            if(mCurrentContextCollection.IsItemTitleValid(NewItemTitle, out string message))
            {
                mCurrentContextCollection.AddItem(NewItemTitle);
                NewItemTitle = null;
            }
            else
                MessageBox.Show(message, "Добавление отменено", MessageBoxButton.OK, MessageBoxImage.Warning);

            
        }

        private void RemoveItem(object obj)
        {
            DataGrid dataGrid = (DataGrid)obj;
            var selectedCells = dataGrid?.SelectedCells;
            if (selectedCells != null && selectedCells.Count > 0)
            {
                var item = selectedCells[0].Item as BaseEntity;
                if (item != null)
                    mCurrentContextCollection.RemoveItem(item.Id);
            }
        }

        private void SaveContextes()
        {
            if (mCurrentContextCollection.IsValidToSave(out string message))
                mDataEditorWorker.SaveEditorContextes();
            else
                MessageBox.Show(message, "Сохранение прервано", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        #endregion

        /// <summary> Действия при загрузке страницы </summary>
        public void OnLoad()
        {
            // Одним из парамметров указаны названия свойств, в которые будет записываться значение нового элемента
            GroupsCollection = new EntityCollection<Group>(mDataExtractionWorker, "Groups", "ShortName");
            DisciplinesCollection = new EntityCollection<Discipline>(mDataExtractionWorker, "Disciplines", "Name");
            TeachersCollection = new EntityCollection<Teacher>(mDataExtractionWorker, "Teachers", "FullName");
            CabinetsCollection = new EntityCollection<Cabinet>(mDataExtractionWorker, "Cabinets", "ShortName");

            // Выбрать первый элемент
            ChangeDataContext(0);

            NewItemTitle = null;
        }

        /// <summary> Действия перед переходом на другую страницу </summary>
        public bool PrepareForNavigating()
        {
            CheckUnsavedChanges();

            mDataEditorWorker.DetachAll();
            return true;
        }
    }
}
