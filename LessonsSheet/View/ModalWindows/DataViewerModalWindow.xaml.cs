using LessonsSheet.DependencyInjection;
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

namespace LessonsSheet.View.ModalWindows
{
    /// <summary>
    /// Логика взаимодействия для DataViewerModalWindow.xaml
    /// </summary>
    public partial class DataViewerModalWindow : Window
    {
        public DataViewerModalWindow()
        {
            InitializeComponent();
            DataContext = DIContainer.Resolve<DataViewerModalWindowViewModel>();
        }

        private void SelectCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext != null)
            {

                var viewmodel = DataContext as DataViewerModalWindowViewModel;
                viewmodel.ChangeCategoryCommand.Execute(((ComboBox)sender).SelectedIndex);
            }
        }
    }
}
