using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace KsiegaPodatkowa.WPF.Contracts;

public interface IWizardConfiguration
{
    string Title { get; }
    Page GetPageByKey(string pageKey);
    Page GetFirstPage();
    Page? GetNextPage(Page currentPage);

    string? GetNextPageKey(string? currentKey);
    //Page? GetPreviousPage(Page currentPage);
    int TotalPages { get; }
}
