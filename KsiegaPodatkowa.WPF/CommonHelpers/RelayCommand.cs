using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace KsiegaPodatkowa.WPF.CommonHelpers;

    public class RelayCommand : ICommand
    {
        Action _TargetExecuteMethod;
        Func<bool>? _TargetCanExecuteMethod;

        public RelayCommand(Action executeMethod)
        {
            _TargetExecuteMethod = executeMethod;
        }

        public RelayCommand(Action executeMethod, Func<bool> canExecuteMethod)
        {
            _TargetExecuteMethod = executeMethod;
            _TargetCanExecuteMethod = canExecuteMethod;
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged!(this, EventArgs.Empty);
        }
        #region ICommand Members

        bool ICommand.CanExecute(object? parameter)
        {
            if (_TargetCanExecuteMethod != null)
            {
                return _TargetCanExecuteMethod();
            }
            if (_TargetExecuteMethod != null)
            {
                return true;
            }
            return false;
        }

        // Beware - should use weak references if command instance lifetime is longer than lifetime of UI objects that get hooked up to command
        // Prism commands solve this in their implementation
        public event EventHandler? CanExecuteChanged = delegate { };

        void ICommand.Execute(object? parameter)
        {
            if (_TargetExecuteMethod != null)
            {
                _TargetExecuteMethod();
            }
        }
        #endregion
    }

    public class RelayCommand<T> : ICommand
    {
        Action<T?> _TargetExecuteMethod;
        Func<T?, bool>? _TargetCanExecuteMethod;

        public RelayCommand(Action<T?> executeMethod)
        {
            _TargetExecuteMethod = executeMethod;
        }

        public RelayCommand(Action<T?> executeMethod, Func<T?,bool> canExecuteMethod)
        {
            _TargetExecuteMethod = executeMethod;
            _TargetCanExecuteMethod = canExecuteMethod;
        }

        public void RaiseCanExecuteChanged() 
        {
             CanExecuteChanged!(this, EventArgs.Empty); 
        }
        #region ICommand Members

        bool ICommand.CanExecute(object? parameter)
        {
            if (_TargetCanExecuteMethod is not null)
            {
                T? tparm = parameter is not null ? (T)parameter : default(T);
                return _TargetCanExecuteMethod(tparm);
            }
            if (_TargetExecuteMethod is not null)
            {
                return true;
            }
            return false;
        }

        // Beware - should use weak references if command instance lifetime is longer than lifetime of UI objects that get hooked up to command
        // Prism commands solve this in their implementation
        public event EventHandler? CanExecuteChanged = delegate { };

        void ICommand.Execute(object? parameter)
        {
            if (_TargetExecuteMethod != null)
            {
                T? tparm = parameter is not null ? (T)parameter : default(T);
                _TargetExecuteMethod(tparm);
            }
        }
        #endregion
    }

