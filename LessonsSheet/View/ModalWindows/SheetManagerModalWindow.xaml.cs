using LessonsSheet.DependencyInjection;
using LessonsSheet.View.Interfaces;
using LessonsSheet.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Unity;

namespace LessonsSheet.View.ModalWindows
{
    /// <summary>
    /// Логика взаимодействия для SheetMangerModalWindow.xaml
    /// </summary>
    public partial class SheetManagerModalWindow : Window, IDialogWindow
    {
        public SheetManagerModalWindow()
        {
            InitializeComponent();

            //IUnityContainer container = DIContainer.Container;
            //DataContext = container.Resolve<SheetManagerModalWindowViewModel>();
            //((SheetManagerModalWindowViewModel)DataContext).Window = this;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //var vm = DataContext as SheetManagerModalWindowViewModel;
            //vm.OnWindowClosing();
        }
    }
}
