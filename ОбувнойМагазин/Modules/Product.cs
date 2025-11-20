using System;

namespace ShoeStoreManagement.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public int ManufacturerID { get; set; }
        public string ManufacturerName { get; set; }
        public string Supplier { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }
        public int StockQuantity { get; set; }
        public decimal Discount { get; set; }
        public string ImagePath { get; set; }

        // Вычисляемое свойство для итоговой цены
        public decimal FinalPrice => Price * (1 - Discount / 100);

        // Свойства для визуального оформления
        public bool HasHighDiscount => Discount > 15;
        public bool IsOutOfStock => StockQuantity == 0;
        public bool HasDiscount => Discount > 0;
    }
}