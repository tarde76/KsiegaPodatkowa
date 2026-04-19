using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.Application.DTOs;

public class ContractorDTO
{
    public Guid Id { get; init; }

    // Internal name
    public string ShortName { get; init; } = null!;

    // NIP
    public string Nip { get; init; } = null!;

    public DateTime CreatedAt { get; init; }
    public string FullName { get; init; } = null!;
    public string? Street { get; init; }
    public string? PostalCode { get; init; }
    public string? City { get; init; }
    public string CountryCode { get; init; } = "PL";
    public string AddressCountryCode { get; init; } = "PL";

}
