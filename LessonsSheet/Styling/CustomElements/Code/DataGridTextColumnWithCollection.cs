using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace LessonsSheet.Styling.CustomElements.Code
{
    public class DataGridTextColumnWithCollection : DataGridTextColumn
    {
        public static readonly DependencyProperty ColumnDataCollectionProperty = DependencyProperty.Register(
            "ColumnDataCollection",
            typeof(ObservableCollection<string>),
            typeof(DataGridTextColumnWithCollection),
            new FrameworkPropertyMetadata(null, null, null));

        public ObservableCollection<string> ColumnDataCollection
        {
            get { return (ObservableCollection<string>)GetValue(ColumnDataCollectionProperty); }
            set { SetValue(ColumnDataCollectionProperty, value); }
        }

        public DataGridTextColumnWithCollection()
        {
        }
    }
}
