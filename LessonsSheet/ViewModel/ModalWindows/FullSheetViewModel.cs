using LessonsSheet.Common.Enums;
using LessonsSheet.Common.Extensions;
using LessonsSheet.Dto;
using LessonsSheet.Settings.Interfaces;
using LessonsSheet.Settings.KeysDicts;
using LessonsSheet.View.ModalWindows;
using LessonsSheet.ViewModel.Base;
using LessonsSheet.Workers.Interfaces;
using LessonsSheet.Styling.Style.LessonDataGrid;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Controls;
using System.Windows;
using LessonsSheet.Styling.CustomElements;
using LessonsSheet.Entities;
using System.Linq;
using AutoMapper;
using System.Windows.Media;
using System.Windows.Documents;
using System.Printing;

namespace LessonsSheet.ViewModel.ModalWindows
{
    public class FullSheetViewModel : BaseViewModel
    {
        public readonly IMapper mMapper;
        public readonly ISheetLoader mSheetLoader;

        public FullSheetViewModel(ISettingsManager settingsManager,
            IMapper mapper,
            ISheetLoader sheetLoader)
            : base(settingsManager)
        {
            mMapper = mapper;
            mSheetLoader = sheetLoader;
            Size = 100;
        }
        #region Properties
        private int mSize;
        public int Size
        {
            get { return mSize; }
            set { mSize = value; OnPropertyChanged("Size"); }
        }

        #endregion
        public void SetDefaultScale(object obj , double sizeX)
        {
            var content = (Border)obj;
            PrintDialog pd = new PrintDialog();
            PrintCapabilities capabilities = pd.PrintQueue.GetPrintCapabilities(pd.PrintTicket);

            double scale = Math.Min(capabilities.PageImageableArea.ExtentWidth / content.ActualWidth, capabilities.PageImageableArea.ExtentHeight /
                          content.ActualHeight);

            content.LayoutTransform = new ScaleTransform(scale, scale);
        }
        public void SizeChange(object obj)
        {
            double scale = Size / 100f;
            ((FixedPage)obj).LayoutTransform = new ScaleTransform(scale, scale);
        }
        public void LoadDay(StackPanel stackPanel, WeekDays weekDay)
        {
            int maxPerDay = (int)mSettingsManager.ConstructorSettingsGet<long>(ConstructorSettingsKeys.LessonsPerDay);
            //int.TryParse(mSettingsManager.ConstructorSettingsGet(ConstructorSettingsKeys.LessonsPerDay), out int maxPerDay);
            var lessonDtos = mSheetLoader.GetLessonDtos(weekDay, maxPerDay).GroupBy(ldto => ldto.Group)
                .OrderBy(x=>x.Key);

            foreach (var grouping in lessonDtos)
            {
                var tableSheet = new TableSheet();
                var lessonsCollection = new ObservableCollection<LessonDtoCombinated>();
                foreach (var lessonDto in grouping)
                {
                    var lessonCombinatedDto = new LessonDtoCombinated();
                    mMapper.Map(lessonDto, lessonCombinatedDto);
                    lessonsCollection.Add(lessonCombinatedDto);
                    tableSheet.Discipline.Header = lessonDto.Group;
                }
                tableSheet.ItemsSource = lessonsCollection;
                stackPanel.Children.Add(tableSheet);
            }
            // ----------------------------------------------------------------------------------------------
            //for (int i = 1; i <= 5; i++)
            //{
            //    TableSheet dataGrid = new TableSheet();
            //    ObservableCollection<LessonDto> test = new ObservableCollection<LessonDto>();
            //    test.Add(new LessonDto { OrderNumber = 1, Discipline = "Иностранный язык,\nАндронникова А.В./Валова И.В", Cabinet = "2-12" });
            //    for (int j = 2; j <= 4; j++)
            //        test.Add(new LessonDto { OrderNumber = j, Discipline = "Системное программирование,\nИвершень А.И.", Cabinet = "2-12" });
            //    test.Add(new LessonDto { OrderNumber = 5, Discipline = "Русский язык и культура речи,\nСергеева И.В.\n(завершающая пара)", Cabinet = "2-12" });
            //    dataGrid.ItemsSource = test;
            //    stackPanel.Children.Add(dataGrid);
            //}
        }
    }
}
