using LessonsSheet.Common.Enums;
using LessonsSheet.Dto.DataViewDto;
using LessonsSheet.Entities;
using LessonsSheet.Settings.Interfaces;
using LessonsSheet.ViewModel.Base;
using LessonsSheet.ViewModel.Utility;
using LessonsSheet.Workers.Interfaces;
using System.Collections;
using System.Collections.ObjectModel;

namespace LessonsSheet.ViewModel
{
    public class DataViewerModalWindowViewModel : BaseViewModel
    {
        private readonly IDataExtractionWorker mDataExtractionWorker;
        public DataViewerModalWindowViewModel(ISettingsManager settingsManager,
            IDataExtractionWorker dataExtractionWorker)
            :base(settingsManager)
        {
            mDataExtractionWorker = dataExtractionWorker;

            OnLoad();
        }

        #region Properties
        private ObservableCollection<string> mContextHeaders;
        public ObservableCollection<string> ContextHeaders
        {
            get { return mContextHeaders; }
            set { mContextHeaders = value; OnPropertyChanged("ContextHeaders"); }
        }

        private IEnumerable mDataCollection;
        public IEnumerable DataCollection
        {
            get { return mDataCollection; }
            set { mDataCollection = value; OnPropertyChanged("DataCollection"); }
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
        #endregion

        private void ChangeDataContext(DataContexts contextType)
        {
            switch (contextType)
            {
                case DataContexts.GroupsData:
                    DataCollection = mDataExtractionWorker.GetContextReadonly<Group, GroupViewDto>();
                    break;
                case DataContexts.DisciplinesData:
                    DataCollection = mDataExtractionWorker.GetContextReadonly<Discipline, DisciplineViewDto>(); ;
                    break;
                case DataContexts.TeachersData:
                    DataCollection = mDataExtractionWorker.GetContextReadonly<Teacher, TeacherViewDto>(); ;
                    break;
                case DataContexts.CabinetsData:
                    DataCollection = mDataExtractionWorker.GetContextReadonly<Cabinet, CabinetViewDto>(); ;
                    break;
                case DataContexts.PayloadsData:
                    break;
            }
        }

        private void OnLoad()
        {
            ContextHeaders = new ObservableCollection<string>() { "Группы", "Дисциплины", "Преподаватели", "Кабинеты", "Нагрузки" };
        }
    }
}
