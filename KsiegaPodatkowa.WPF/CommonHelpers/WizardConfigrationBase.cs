using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows.Controls;

namespace KsiegaPodatkowa.WPF.CommonHelpers;

public abstract class WizardConfigurationBase
{
    internal abstract Dictionary<string, Page> Pages { get; }
    public int TotalPages => Pages.Count;
    public Page GetFirstPage()
    {
        Debug.Assert(TotalPages > 0, "Wizard must have at least one page");

        return Pages.First().Value;
    }

    public string? GetNextPageKey(string? currentKey) =>
        currentKey switch
        {
            null => Pages.Keys.FirstOrDefault(),
            _ => Pages.Keys.SkipWhile(key => key != currentKey)
                            .Skip(1)
                            .FirstOrDefault()
        };

    public Page? GetNextPage(Page currentPage)
    {
        Debug.Assert(Pages.Values.Contains(currentPage), "Current page must be part of the wizard");

        return Pages.Values
                     .SkipWhile(page => page != currentPage)
                     .Skip(1).FirstOrDefault();
    }

    public Page GetPageByKey(string pageKey)
    {
        if (!Pages.TryGetValue(key: pageKey, value: out var page))
            throw new InvalidOperationException(message: $"Page with key {pageKey} not found in wizard configuration");

        return page;
    }

    public Page? GetPreviousPage(Page currentPage)
    {
        Debug.Assert(Pages.Values.Contains(currentPage), "Current page must be part of the wizard");

        return Pages.Values.Reverse()
                            .SkipWhile(page => page != currentPage)
                            .Skip(1).FirstOrDefault();
    }

}

