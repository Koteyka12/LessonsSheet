using LessonsSheet.View.ModalWindows;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
namespace LessonsSheet.Styling.Style.Window.ModalWindow.CustomModalWindow
{
    internal static class LocalExtensions
    {
        public static void ForWindowFromTemplate(this object templateFrameworkElement, Action<DataViewerModalWindow> action)
        {
            DataViewerModalWindow window = ((FrameworkElement)templateFrameworkElement).TemplatedParent as DataViewerModalWindow;
            if (window != null) action(window);

        }

        public static IntPtr GetWindowHandle(this MainWindow window)
        {
            WindowInteropHelper helper = new WindowInteropHelper(window);
            return helper.Handle;
        }
    }
    public partial class CustomModalWindowCodeBehind
    {
        void CloseButtonClick(object sender, RoutedEventArgs e)
        {
            sender.ForWindowFromTemplate(w => SystemCommands.CloseWindow(w));
        }

        void MinButtonClick(object sender, RoutedEventArgs e)
        {
            sender.ForWindowFromTemplate(w => SystemCommands.MinimizeWindow(w));
        }
    }
}
