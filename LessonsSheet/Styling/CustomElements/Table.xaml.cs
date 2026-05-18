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
    public partial class Table : UserControl
    {
        #region Dependency Properties 
        public static readonly DependencyProperty RowsCountProperty = DependencyProperty.Register(
                    "RowsCount",
                    typeof(int),
                    typeof(Table),
                    new FrameworkPropertyMetadata(cDefaultRowsCount, null, null));

        public int RowsCount
        {
            get { return (int)GetValue(RowsCountProperty); }
            set { SetValue(RowsCountProperty, value); }
        }

        public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
                    "Header",
                    typeof(string),
                    typeof(Table),
                    new FrameworkPropertyMetadata(cDefaultHeader, null, null));

        public string Header
        {
            get { return (string)GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }

        public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
            "ItemsSource", 
            typeof(IEnumerable),
            typeof(Table), 
            new PropertyMetadata(null));

        public IEnumerable ItemsSource
        {
            get { return (IEnumerable)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        //--- Коллекции данных для колонок
        // Буффер данных преподавателей
        public static readonly DependencyProperty TeachersCollectionProperty = DependencyProperty.Register(
            "TeachersCollection",
            typeof(ObservableCollection<string>),
            typeof(Table),
            new FrameworkPropertyMetadata(null, null, null));

        public ObservableCollection<string> TeachersCollection
        {
            get { return (ObservableCollection<string>)GetValue(TeachersCollectionProperty); }
            set { SetValue(TeachersCollectionProperty, value); }
        }
        // Буффер данных дисциплин
        public static readonly DependencyProperty DisciplinesCollectionProperty = DependencyProperty.Register(
            "DisciplinesCollection",
            typeof(ObservableCollection<string>),
            typeof(Table),
            new FrameworkPropertyMetadata(null, null, null));

        public ObservableCollection<string> DisciplinesCollection
        {
            get { return (ObservableCollection<string>)GetValue(DisciplinesCollectionProperty); }
            set { SetValue(DisciplinesCollectionProperty, value); }
        }
        // Буффер данных кабинетов
        public static readonly DependencyProperty CabinetsCollectionProperty = DependencyProperty.Register(
            "CabinetsCollection",
            typeof(ObservableCollection<string>),
            typeof(Table),
            new FrameworkPropertyMetadata(null, null, null));

        public ObservableCollection<string> CabinetsCollection
        {
            get { return (ObservableCollection<string>)GetValue(CabinetsCollectionProperty); }
            set { SetValue(CabinetsCollectionProperty, value); }
        }
        //----

        #endregion

        public delegate void ValueSelectionHandler(Guid lessonId, string value, ColumnDataTypes dataType);
        public event ValueSelectionHandler ValueSelected;

        private const int cDefaultRowsCount = 4;
        private const string cDefaultHeader = "День недели";
        public Table()
        {
            InitializeComponent();
        }

        #region DataGrid's event handlers
        private void DataGridCell_Selected(object sender, RoutedEventArgs e)
        {
            // Приступить к изменению в один клик
            // Lookup for the source to be DataGridCell
            if (e.OriginalSource.GetType() == typeof(DataGridCell))
            {
                // Starts the Edit on the cell;
                DataGrid grid = (DataGrid)sender;
                grid.BeginEdit(e);
            }
        }
        #endregion

        #region SearchComboBox'es event handlers
        private void SearchComboBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchComboBox = (SearchComboBox)sender;
            var textBox = (TextBox)e.OriginalSource;

            // Отмена выделения текста при изменении текста
            int SelectionIndex = textBox.SelectionStart;
            textBox.Select(SelectionIndex, 0);
           
            // Фильтрация коллекции по введеному тексту
            if (searchComboBox.SelectedItem == null)
            {
                CollectionView cv = (CollectionView)CollectionViewSource.GetDefaultView(searchComboBox.ItemsSource);
                if(searchComboBox.Text != null)
                    cv.Filter = s => ((string)s).IndexOf(searchComboBox.Text, StringComparison.CurrentCultureIgnoreCase) >= 0;
            }
            //searchComboBox.SelectedItem = null;           // Предположительно, костыль для более корректной отработки ввода текста
                                                            // но, при использовании, вредит лишним выполнением SearchComboBox_SelectionChanged(...)
        }

        private void SearchComboBox_DropDownOpened(object sender, EventArgs e)
        {
            var searchComboBox = (SearchComboBox)sender;

            // Очистка текста для нового "поискового" ввода
            searchComboBox.Text = "";
        }

        private void SearchComboBox_DropDownClosed(object sender, EventArgs e)
        {
            var searchComboBox = (SearchComboBox)sender;

            // Очистка фильтров при закрытии drop down
            CollectionView collectionView = (CollectionView)CollectionViewSource.GetDefaultView(searchComboBox.ItemsSource);
            collectionView.Filter = null;
        }

        private void SearchComboBox_SelectionChanged(object sender, SelectionChangedEventArgs args)
        {
            var searchComboBox = (SearchComboBox)sender;

            var value = searchComboBox.SelectedItem as string;
            if(value.HasValue())
                SelectValue(searchComboBox.LessonID, value, searchComboBox.ColumnDataType);
        }
        #endregion

        private void SelectValue(Guid lessonId, string value, ColumnDataTypes dataType)
        {
            ValueSelected?.Invoke(lessonId, value, dataType);
        }
    }
}
