using System;
using System.Runtime.Intrinsics.Arm;

namespace Products
{
    public class Product
    {
        public int Id{ get; set;}
        public string? Name{ get; set;}
        public string? Cod_SKU{ get; set;}
        public int Stock{ get; set;}
        public int StockMin{ get; set;}

        public bool IsStockMin()
        {
            return Stock <= StockMin;
        }
    }
}