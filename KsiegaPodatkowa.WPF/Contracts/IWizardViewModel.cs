using KsiegaPodatkowa.WPF.CommonHelpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.WPF.Contracts;

public interface IWizardViewModel
{
    string? Title { get; }
    bool CanClose() => true;
    void OnWizardClosed(bool wizardResult) { }
    bool? Result { get; set; }
    string? CurrentPage { get; set; }
    bool NavigationButtonsVisible { get; set; }
    IWizardConfiguration PageResolverService { get; }   
    public RelayCommand MoveToNextPage { get; }
    public bool ShowNextPage { get; set; }
    public bool ShowPreviousPage { get; set; }

}
