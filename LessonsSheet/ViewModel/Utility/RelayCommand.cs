using System;
using System.Windows.Input;

namespace LessonsSheet.ViewModel.Utility
{
    public class RelayCommand : ICommand
    {
        private Action<object> mExecute;
        private Func<object, bool> mCanExecute;

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            this.mExecute = execute;
            this.mCanExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return this.mCanExecute == null || this.mCanExecute(parameter);
        }

        public void Execute(object parameter)
        {
            this.mExecute(parameter);
        }
    }
}
