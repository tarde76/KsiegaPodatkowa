using KsiegaPodatkowa.Domain.Contracts;
using KsiegaPodatkowa.Domain.Entities;
using KsiegaPodatkowa.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace KsiegaPodatkowa.Infrastructure.Repositories;

public class ContractorRepository : GenericRepository<Contractor>, IContractorRepository
{
    public ContractorRepository(AppDbContext dBContext) : base(dBContext)
    {
    }
}
