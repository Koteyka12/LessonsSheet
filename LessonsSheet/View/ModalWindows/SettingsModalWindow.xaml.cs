using LessonsSheet.DependencyInjection;
using LessonsSheet.ViewModel.ModalWindows;
using System.Text.RegularExpressions;
using System.Windows;

namespace LessonsSheet.View.ModalWindows
{
    /// <summary>
    /// Логика взаимодействия для SettingsModalWindow.xaml
    /// </summary>
    public partial class SettingsModalWindow : Window
    {
        public SettingsModalWindow()
        {
            InitializeComponent();
            DataContext = DIContainer.Resolve<SettingsModalWindowViewModel>();
        }

    }
}
