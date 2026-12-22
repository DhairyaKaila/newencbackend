namespace ENC.API.DTOs.Responses.Operations
{
    public class VendorMaterialItemResponse
    {
        public int MaterialID { get; set; }
        public string? MaterialName { get; set; }
        public int UnitID { get; set; }
        public string? UnitName { get; set; }
        public string? UnitSymbol { get; set; }
        public int ReceiptCount { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
        public List<VendorMaterialReceiptItemResponse> Receipts { get; set; } = new();
    }
}
