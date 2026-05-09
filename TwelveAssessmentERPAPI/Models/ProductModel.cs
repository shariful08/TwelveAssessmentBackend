namespace TwelveAssessmentERPAPI.Models
{
    public class ProductModel : BaseModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Barcode { get; set; }
        public decimal ProductPrice { get; set; }
        public int ProductStock { get; set; }

    }
}
