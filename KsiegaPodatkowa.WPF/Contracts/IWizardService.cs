using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.WPF.Contracts;

public interface IWizardService
{
    IWizardService AddWizard<TWizardViewModel, TWizardConfiguration>()
        where TWizardViewModel : IWizardViewModel
        where TWizardConfiguration : IWizardConfiguration;
    TWizardViewModel InstantiateWizardViewModel<TWizardViewModel>() where TWizardViewModel : IWizardViewModel;
    bool ShowWizard<TWizardViewModel>() where TWizardViewModel : IWizardViewModel;
    bool ShowWizard<TWizardViewModel>(Action<TWizardViewModel, bool> callback) where TWizardViewModel : IWizardViewModel;
    bool ShowWizard<TWizardViewModel>(Func<TWizardViewModel, bool, Task> callback) where TWizardViewModel : IWizardViewModel;
    bool ShowWizard<TWizardViewModel>(TWizardViewModel wizardViewModel) where TWizardViewModel : IWizardViewModel;
    bool ShowWizard<TWizardViewModel>(TWizardViewModel wizardViewModel, Action<TWizardViewModel, bool> callback) where TWizardViewModel : IWizardViewModel;
    bool ShowWizard<TWizardViewModel>(TWizardViewModel wizardViewModel, Func<TWizardViewModel, bool, Task> callback) where TWizardViewModel : IWizardViewModel;
}
