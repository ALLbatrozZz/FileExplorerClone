using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FEC_MVVM.Commands
{
    //RelayComand implements ICommand, this allows that the buttons and other controls of WPF runs methods of our ViewModel
    public class RelayCommand : ICommand
    {
        //Saves the method that will run when the command is activated.
        private readonly Action<object> _execute;
        //Saves a function that choices if the command can run or not.
        private readonly Func<object, bool> _canExecute;

        //CONSTRUCTOR
        //execute -> Method to be executed when using the command.
        //canExecute -> Opcional method that indicates if the command is allowed.
        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        //Here if _canExecute doesnt exists we return true; if it exists we run the function to obtain an answer
        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);

        //WPF calls this method when the user activates the command, heres we run the stored action.
        public void Execute(object parameter) => _execute(parameter);

        //Event used by WPF to know when to check CanExecute() again, this allow enable or disable buttons automatically.
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
