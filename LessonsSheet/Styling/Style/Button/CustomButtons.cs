using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace LessonsSheet.Styling.Style.Button
{
    public class CustomButtons : System.Windows.Controls.Button
    {
        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
                    "Text",
                    typeof(string),
                    typeof(CustomButtons),
                    new FrameworkPropertyMetadata(default(string), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }
    }
}
