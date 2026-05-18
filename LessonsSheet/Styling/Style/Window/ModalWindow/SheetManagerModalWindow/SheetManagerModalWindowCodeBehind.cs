using LessonsSheet.View.ModalWindows;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Interop;

namespace LessonsSheet.Styling.Style.Window.ModalWindow.SheetManagerModalWindow
{
    internal static class LocalExtensions
    {
        public static void ForWindowFromTemplate(this object templateFrameworkElement, Action<View.ModalWindows.SheetManagerModalWindow> action)
        {
            View.ModalWindows.SheetManagerModalWindow window = ((FrameworkElement)templateFrameworkElement).TemplatedParent as View.ModalWindows.SheetManagerModalWindow;
            if (window != null) action(window);

        }

        public static IntPtr GetWindowHandle(this MainWindow window)
        {
            WindowInteropHelper helper = new WindowInteropHelper(window);
            return helper.Handle;
        }
    }
    public partial class SheetManagerModalWindowCodeBehind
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
