using LessonsSheet.Common.Enums;
using LessonsSheet.DependencyInjection;
using LessonsSheet.View;
using LessonsSheet.View.Interfaces;
using LessonsSheet.ViewModel;
using LessonsSheet.ViewModel.ModalWindows.Service;
using System;
using System.Windows;
using System.Windows.Input;
using Unity;

namespace LessonsSheet
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IClosable
    {
        private void Window_MouseDown(object sender, MouseButtonEventArgs e) => Keyboard.ClearFocus();
        public MainWindow()
        {
            InitializeComponent();
            IUnityContainer container = DIContainer.Container;

            container.Resolve<IModalWindowService>().SetHostWindow(this);

            DataContext = container.Resolve<MainWindowViewModel>();
            ((MainWindowViewModel)DataContext).Window = this;
            ((MainWindowViewModel)DataContext).InitializeView(contentControl);
        }

        ~MainWindow()
        {
        }
    }
}
