using KsiegaPodatkowa.WPF.CommonHelpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace FileOrganizer.WPF.CommonViews;

public class DialogContainerViewModelBase : BindableBase
{
    public string? Title
    {
        get;
        set => SetProperty(ref field, value);
    }
}