using LogicStock.BLL.DTOs.BoundVM;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Services.Abstraction
{
    public  interface IOutBoundService
    {
        Task<List<string>> ValidateAsync(InBoundDTO dto);
        Task<bool> ReceiveStockAsync(InBoundDTO inbound);
    }
}
