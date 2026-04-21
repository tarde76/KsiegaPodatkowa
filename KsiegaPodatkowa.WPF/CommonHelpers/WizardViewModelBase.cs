using KsiegaPodatkowa.WPF.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.WPF.CommonHelpers;

public abstract class WizardViewModelBase(IWizardConfiguration wizardConfiguration) : BindableBase, IWizardViewModel
{
    internal virtual IWizardConfiguration WizardConfiguration { get; } = wizardConfiguration;
    public virtual IWizardConfiguration PageResolverService => WizardConfiguration;

    public virtual RelayCommand MoveToNextPage => field ??= new RelayCommand(ExecuteMoveToNextPage);
    internal virtual void ExecuteMoveToNextPage()
    {
        CurrentPage = WizardConfiguration.GetNextPageKey(CurrentPage);
    }
    internal void CloseWizard(bool dialogResult) => Result = dialogResult;
    public virtual void OnWizardClosed(bool wizardResult) { }
    public abstract string? Title { get; }
    public bool? Result { get; set => SetProperty(ref field, value); }
    public virtual string? CurrentPage { get; set => SetProperty(ref field, value); }
    public virtual bool NavigationButtonsVisible { get; set => SetProperty(ref field, value); } = true;
    public object? InitialData { get; set; }
    public bool ShowNextPage { get; set => SetProperty(ref field, value); }
    public bool ShowPreviousPage { get; set => SetProperty(ref field, value); }
}
