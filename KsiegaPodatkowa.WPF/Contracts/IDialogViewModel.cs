using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.WPF.Contracts
{
    public interface IDialogViewModel
    {
        string? Title { get; set; }
        bool CanClose() => true;
        bool? Result { get; }
        void OnDialogClosed(bool dialogResult) { }
    }
}
