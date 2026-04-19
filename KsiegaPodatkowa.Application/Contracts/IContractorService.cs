using CommonTypesLibrary.Result;
using KsiegaPodatkowa.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.Application.Contracts;

public interface IContractorService
{
    Task<Result> GetContractorByIdAsync(int id);

    Task<Result<IEnumerable<ContractorDTO>>> GetAllContractorsAsync();
}
