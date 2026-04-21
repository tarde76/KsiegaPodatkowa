using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace KsiegaPodatkowa.WPF.CommonHelpers;

public class BindableBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged = delegate { };

    protected void SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(propertyName);

        if (EqualityComparer<T>.Default.Equals(storage, value)) return;

        storage = value;
        
        OnPropertyChanged(propertyName);
        
    }

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged!(this, new PropertyChangedEventArgs(propertyName));
    }
}
