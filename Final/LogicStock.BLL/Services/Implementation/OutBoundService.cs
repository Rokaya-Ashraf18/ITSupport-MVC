using LogicStock.BLL.DTOs.BoundVM;
using LogicStock.BLL.Services.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Services.Implementation
{
    public class OutBoundService : IOutBoundService
    {
        public Task<bool> IssueStockAsync(InBoundDTO inbound)
        {
            throw new NotImplementedException();
        }

        public Task<List<string>> ValidateAsync(InBoundDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
