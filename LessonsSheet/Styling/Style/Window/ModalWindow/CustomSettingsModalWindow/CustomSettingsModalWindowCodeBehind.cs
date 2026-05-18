using LessonsSheet.View.ModalWindows;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
namespace LessonsSheet.Styling.Style.Window.ModalWindow.CustomSettingsModalWindow
{
    internal static class LocalExtensions
    {
        public static void ForWindowFromTemplate(this object templateFrameworkElement, Action<SettingsModalWindow> action)
        {
            SettingsModalWindow window = ((FrameworkElement)templateFrameworkElement).TemplatedParent as SettingsModalWindow;
            if (window != null) action(window);

        }

        public static IntPtr GetWindowHandle(this MainWindow window)
        {
            WindowInteropHelper helper = new WindowInteropHelper(window);
            return helper.Handle;
        }
    }
    public partial class CustomSettingsModalWindowCodeBehind
    {
        void CloseButtonClick(object sender, RoutedEventArgs e)
        {
            sender.ForWindowFromTemplate(w => SystemCommands.CloseWindow(w));
        }
    }
}
