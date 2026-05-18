using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace LessonsSheet.Styling.Style.ComboBox
{
    public class ComboBox : System.Windows.Controls.ComboBox
    {
        public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
                    "Header",
                    typeof(string),
                    typeof(ComboBox),
                    new FrameworkPropertyMetadata("", null, null));

        public string Header
        {
            get { return (string)GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }
    }
}
