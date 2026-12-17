using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommerceFlow.ConsolUI.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = "";//otomatik uygulanan prop - auto implemented property
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string ProductCode { get; set; } = "";
        public int CategoryId { get; set; }
        public bool IsActive { get; set; }
    }
}
