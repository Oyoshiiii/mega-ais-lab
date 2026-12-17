using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ViewModel
{
    public class RelayCommand : ICommand
    {
        /// <summary>
        /// событие уведомляющее об изменении возможности выполнения команды
        /// </summary>
        public event EventHandler CanExecuteChanged;

        private event Action _execute;
        private event Func<bool> _canExecute;

        /// <summary>
        /// инициализирует команду с действием и проверкой возможности выполнения
        /// </summary>
        /// <param name="execute">действие которое выполняет команда</param>
        /// <param name="canExecute">возможность выполнения команды</param>
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        /// <summary>
        /// выполнение команды
        /// </summary>
        /// <param name="parameter">параметр команды</param>
        public void Execute(object parameter)
        {
            _execute();
        }

        /// <summary>
        /// проверка возможности выполнения команды
        /// </summary>
        /// <param name="parameter">параметр команды</param>
        /// <returns>возможность выполнения команды</returns>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null ? true : _canExecute();
        }
    }
}
