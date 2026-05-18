using LessonsSheet.Common.Enums;
using System;
using System.Windows;

namespace LessonsSheet.Styling.Style.ComboBox
{
    public class SearchComboBox : System.Windows.Controls.ComboBox
    {
        #region Dependency Property
        // Тип данных колонки
        public static readonly DependencyProperty ColumnDataTypeProperty = DependencyProperty.Register(
                    "ColumnDataType",
                    typeof(ColumnDataTypes),
                    typeof(SearchComboBox),
                    new FrameworkPropertyMetadata(ColumnDataTypes.Unknown, null, null));

        public ColumnDataTypes ColumnDataType
        {
            get { return (ColumnDataTypes)GetValue(ColumnDataTypeProperty); }
            set { SetValue(ColumnDataTypeProperty, value); }
        }

        // ID урока
        public static readonly DependencyProperty LessonIDProperty = DependencyProperty.Register(
                    "LessonID",
                    typeof(Guid),
                    typeof(SearchComboBox),
                    new FrameworkPropertyMetadata(Guid.Empty, null, null));

        public Guid LessonID
        {
            get { return (Guid)GetValue(LessonIDProperty); }
            set { SetValue(LessonIDProperty, value); }
        }
        #endregion
    }
}
