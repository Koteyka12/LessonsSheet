using LessonsSheet.Common.Enums;
using LessonsSheet.DependencyInjection;
using LessonsSheet.Settings.Interfaces;
using LessonsSheet.View;
using LessonsSheet.View.Interfaces;
using LessonsSheet.View.ModalWindows;
using LessonsSheet.ViewModel.Base;
using LessonsSheet.ViewModel.ModalWindows.Service;
using LessonsSheet.ViewModel.Utility;
using System.Windows.Controls;

namespace LessonsSheet.ViewModel
{
    public class MainWindowViewModel : BaseViewModel
    {
        private readonly DataEditorPage mDataEditorPage;
        private readonly LessonSheetConstructorPage mLessonSheetConstructorPage;
        private IMainWindowPage mCurrentPage;
        public IClosable Window { get; set; }

        public MainWindowViewModel(ISettingsManager settingsManager)
            : base (settingsManager)
        {
            mDataEditorPage = new DataEditorPage();
            mLessonSheetConstructorPage = new LessonSheetConstructorPage();

            // Соответствует первой загружаемой странице. Должно быть аналогичным с MainWindow.xaml.cs
            mCurrentPage = mLessonSheetConstructorPage;
        }
        /// <summary> Отображение страницы при первом запуске </summary>
        public void InitializeView(ContentControl contentControl)
            => contentControl.Content = mLessonSheetConstructorPage;
        #region Commands
        private RelayCommand mTransitionPageToDataEditorCommand;
        public RelayCommand TransitionPageToDataEditorCommand
        {
            get
            {
                return mTransitionPageToDataEditorCommand ??= new RelayCommand(obj =>
                {
                    NavigateToPage(MainWindowPages.DataEditorPage, obj);
                });
            }
        }

        

        private RelayCommand mTransitionPageToSheetConstuctorCommand;
        public RelayCommand TransitionPageToSheetConstuctorCommand
        {
            get
            {
                return mTransitionPageToSheetConstuctorCommand ??= new RelayCommand(obj =>
                {
                    NavigateToPage(MainWindowPages.LessonsSheetConstructorPage, obj);
                });
            }
        }

        private RelayCommand mOpenSheetFileCommand;
        public RelayCommand OpenSheetFileCommand
        {
            get
            {
                return mOpenSheetFileCommand ??= new RelayCommand(obj =>
                {
                    ((LessonSheetConstructorViewModel)mLessonSheetConstructorPage.DataContext).ReadSheetFromFile();
                });
            }
        }

        private RelayCommand mSaveSheetFileCommand;
        public RelayCommand SaveSheetFileCommand
        {
            get
            {
                return mSaveSheetFileCommand ??= new RelayCommand(obj =>
                {
                    ((LessonSheetConstructorViewModel)mLessonSheetConstructorPage.DataContext).WriteSheetToFile();
                });
            }
        }

        private RelayCommand mOpenSettingsModalWindowCommand;
        public RelayCommand OpenSettingsModalWindowCommand
        {
            get
            {
                return mOpenSettingsModalWindowCommand ??= new RelayCommand(obj =>
                {
                    DIContainer.Resolve<IModalWindowService>().OpenModalDialog<SettingsModalWindow>();
                });
            }
        }
        #endregion

        private void NavigateToPage(MainWindowPages mainWindowPage, object content)
        {
            if (!mCurrentPage.PrepareForNavigating())
                return;

           switch (mainWindowPage)
            {
                case MainWindowPages.LessonsSheetConstructorPage:
                    ((ContentControl)content).Content = mLessonSheetConstructorPage;
                    mCurrentPage = mLessonSheetConstructorPage;
                    break;
                case MainWindowPages.DataEditorPage:
                    ((ContentControl)content).Content = mDataEditorPage;
                    mCurrentPage = mDataEditorPage;
                    break;
            }

            mCurrentPage.OnLoad();
        }
    }
}
