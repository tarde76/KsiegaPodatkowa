using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.Domain.Entities;

public class ContractorDetails
{
    public Guid Id { get; init; }
    public Guid ContractorId { get; init; }

    public string FullName { get; init; } = null!;
    public string? Street { get; init; }
    public string? PostalCode { get; init; }
    public string? City { get; init; }
    public string CountryCode { get; init; } = "PL";
    public string AddressCountryCode { get; init; } = "PL";

    public DateTime ValidFrom { get; init; }
    public DateTime? ValidUntil { get; set; }  // null = current data
}
