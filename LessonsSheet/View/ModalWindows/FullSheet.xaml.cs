using LessonsSheet.Common.Enums;
using LessonsSheet.DependencyInjection;
using LessonsSheet.ViewModel.ModalWindows;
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
    /// Логика взаимодействия для FullSheet.xaml
    /// </summary>
    public partial class FullSheet : Window
    {

        public FullSheet()
        {
            InitializeComponent();

            IUnityContainer container = DIContainer.Container;
            DataContext = container.Resolve<FullSheetViewModel>();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ((FullSheetViewModel)DataContext).LoadDay(MondayStackPanel, WeekDays.Monday);
            ((FullSheetViewModel)DataContext).LoadDay(TuesdayStackPanel, WeekDays.Tuesday);
            ((FullSheetViewModel)DataContext).LoadDay(WednesdayStackPanel, WeekDays.Wednesday);
            ((FullSheetViewModel)DataContext).LoadDay(ThursdayStackPanel, WeekDays.Thursday);
            ((FullSheetViewModel)DataContext).LoadDay(FridayStackPanel, WeekDays.Friday);
            
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) => ((FullSheetViewModel)DataContext).SizeChange(Page);

        private void FullSheetRoot_ContentRendered(object sender, EventArgs e) => ((FullSheetViewModel)DataContext).SetDefaultScale(Content, Page.ActualWidth);
    }
}
