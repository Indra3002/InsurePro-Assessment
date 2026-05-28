namespace IceCreamSalesAnalyzer.Models
{
    public class SaleRecord
    {
        public string Date { get; set; }
        public string SKU { get; set; }

        public double UnitPrice { get; set; }
        public int Quantity { get; set; }
        public double TotalPrice { get; set; }
    }
}
