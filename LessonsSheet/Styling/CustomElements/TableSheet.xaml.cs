using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.Collections;
using System.Windows.Data;
using System.Linq;
using System;
using LessonsSheet.Styling.Style.ComboBox;
using LessonsSheet.Common.Enums;
using LessonsSheet.Common.Extensions;

namespace LessonsSheet.Styling.CustomElements
{
    /// <summary>
    /// Логика взаимодействия для Table.xaml
    /// </summary>
    /// 
    public partial class TableSheet : UserControl
    {
        #region Dependency Properties 

        public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
            "ItemsSource", 
            typeof(IEnumerable),
            typeof(TableSheet), 
            new PropertyMetadata(null));

        public IEnumerable ItemsSource
        {
            get { return (IEnumerable)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }
        #endregion

        public TableSheet()
        {
            InitializeComponent();
        }
    }
}
