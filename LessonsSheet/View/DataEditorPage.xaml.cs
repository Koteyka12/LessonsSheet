using System.Windows.Controls;
using LessonsSheet.ViewModel;
using LessonsSheet.DependencyInjection;
using Unity;
using LessonsSheet.View.Interfaces;
using System.Windows.Input;

namespace LessonsSheet.View
{
    /// <summary>
    /// Логика взаимодействия для DataEditorPage.xaml
    /// </summary>
    public partial class DataEditorPage : UserControl, IMainWindowPage
    {
        public DataEditorPage()
        {
            InitializeComponent();

            IUnityContainer container = DIContainer.Container;
            DataContext = container.Resolve<DataEditorPageViewModel>();
        }

        public void OnLoad()
            => ((DataEditorPageViewModel)DataContext).OnLoad();

        public bool PrepareForNavigating()
        {
            return ((DataEditorPageViewModel)DataContext).PrepareForNavigating();
        }

        private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext != null)
            {

                var viewmodel = DataContext as DataEditorPageViewModel;
                viewmodel.ChangeCategoryCommand.Execute(((TabControl)sender).SelectedIndex);
            }
        }

    }
}
