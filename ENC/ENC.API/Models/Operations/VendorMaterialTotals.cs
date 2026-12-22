namespace ENC.API.Models.Operations
{
    public class VendorMaterialTotals
    {
        public int VendorID { get; set; }
        public string? VendorName { get; set; }
        public List<VendorMaterialItem> Items { get; set; } = new();
    }
}
