using LogicStock.BLL.DTOs.BoundVM;
using LogicStock.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Services.Abstraction
{
    public interface IInBoundSrvice
    {
        Task<List<string>> ValidateAsync(InBoundDTO dto);
        Task<bool> ReceiveStockAsync(InBoundDTO inbound);
    }
}
