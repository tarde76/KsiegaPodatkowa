using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace KsiegaPodatkowa.WPF.Contracts
{
    public interface IDialogService
    {
        IDialogService AddDialog<TViewModel, TView>()
            where TViewModel : IDialogViewModel
            where TView : UserControl;
        bool ShowDialog<TDialogViewModel>() where TDialogViewModel : IDialogViewModel;
        bool ShowDialog<TDialogViewModel>(Action<TDialogViewModel, bool> callback) where TDialogViewModel : IDialogViewModel;
        bool ShowDialog<TDialogViewModel>(Func<TDialogViewModel, bool, Task> callback) where TDialogViewModel : IDialogViewModel;
        bool ShowDialog<TDialogViewModel>(TDialogViewModel dialogViewModel) where TDialogViewModel : IDialogViewModel;
        bool ShowDialog<TDialogViewModel>(TDialogViewModel dialogViewModel, Action<TDialogViewModel, bool> callback) where TDialogViewModel : IDialogViewModel;
        bool ShowDialog<TDialogViewModel>(TDialogViewModel dialogViewModel, Func<TDialogViewModel, bool, Task> callback) where TDialogViewModel : IDialogViewModel;
    }
}
