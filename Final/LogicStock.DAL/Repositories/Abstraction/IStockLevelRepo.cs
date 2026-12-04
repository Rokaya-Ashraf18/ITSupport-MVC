using LogicStock.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Repositories.Abstraction
{
    public interface IStockLevelRepo
    {
        Task<StockLevel> GetStockLevelByWharehouseAndProduct(int wharehouseId, int productId);
        //Task<bool> AddNewStockLevel(StockLevel stockLevel);
        //Task<bool> UpdateStockLevel(StockLevel stockLevel);
    }
}
