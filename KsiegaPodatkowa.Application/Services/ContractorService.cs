using CommonTypesLibrary.Result;
using KsiegaPodatkowa.Application.Contracts;
using KsiegaPodatkowa.Application.DTOs;
using KsiegaPodatkowa.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.Application.Services;

public class ContractorService : IContractorService
{
    public Task<Result<IEnumerable<ContractorDTO>>> GetAllContractorsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Result> GetContractorByIdAsync(int id)
    {
        throw new NotImplementedException();
    }
}
