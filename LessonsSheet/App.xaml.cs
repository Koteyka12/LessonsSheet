using LessonsSheet.DependencyInjection;
using System.Windows;
using Unity;

namespace LessonsSheet
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Setting up dependency injection container
            IUnityContainer container = DIContainer.Container;
            container.ContainerSetup();

            //var viewModel = container.Resolve<LessonSheetConstructorViewModel>(); // TODO: Настроить resolve VM'ок нужных страниц
            //var window = new MainWindow { DataContext = viewModel };
            var window = new MainWindow();
           window.Show();
        }
    }
}
