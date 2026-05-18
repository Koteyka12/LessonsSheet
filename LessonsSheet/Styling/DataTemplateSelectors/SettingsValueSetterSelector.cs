using LessonsSheet.Dto.Settings;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace LessonsSheet.Styling.DataTemplateSelectors
{
    public class SettingsValueSetterSelector : DataTemplateSelector
    {
        public override DataTemplate
            SelectTemplate(object item, DependencyObject container)
        {
            FrameworkElement element = container as FrameworkElement;
            var setting = item as Setting;
            var settingType = setting.Value.GetType();
            if (settingType == typeof(bool)) return element.FindResource("DataBool") as DataTemplate;
            else if (settingType == typeof(int)) return element.FindResource("DataInt") as DataTemplate;
            else return element.FindResource("DataString") as DataTemplate;
        }
    }
}
