using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.Domain.Entities;

public sealed class Contractor
{
    public Guid Id { get; init; }

    // Internal name
    public string ShortName { get; init; } = null!;

    // NIP
    public string Nip { get; init; } = null!;

    public DateTime CreatedAt { get; init; }

    // details history, ordered by ValidFrom desc
    public IReadOnlyCollection<ContractorDetails> Details { get; init; }
        = new List<ContractorDetails>();

    // current details (ValidUntil == null)
    public ContractorDetails? CurrentDetails =>
        Details.SingleOrDefault(d => d.ValidUntil == null);
}
