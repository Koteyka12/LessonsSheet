using LessonsSheet.Common.Enums;
using LessonsSheet.DependencyInjection;
using LessonsSheet.Dto;
using LessonsSheet.View.Interfaces;
using LessonsSheet.ViewModel;
using System;
using System.Windows.Controls;
using Unity;

namespace LessonsSheet.View
{
    /// <summary>
    /// Логика взаимодействия для LessonSheetConstructorPage.xaml
    /// </summary>
    public partial class LessonSheetConstructorPage : UserControl, IMainWindowPage
    {
        public LessonSheetConstructorPage()
        {

            InitializeComponent();

            IUnityContainer container = DIContainer.Container;
            DataContext = container.Resolve<LessonSheetConstructorViewModel>();
        }

        ~LessonSheetConstructorPage()
        {
        }

        public void OnLoad()
            => ((LessonSheetConstructorViewModel)DataContext).OnLoad();

        public bool PrepareForNavigating()
        {
            return ((LessonSheetConstructorViewModel)DataContext).PrepareForNavigating();
        }

        private void Table_ValueSelected(Guid lessonId, string value, ColumnDataTypes dataType)
        {
            var viewmodel = DataContext as LessonSheetConstructorViewModel;

            var changingValueData = new ValueChangingDto() 
            {
                LessonId = lessonId,
                Value = value,
                ColumnDataType = dataType
            };
            viewmodel.ChangeLessonValueCommand.Execute(changingValueData);
        }
    }
}
