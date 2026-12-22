namespace ENC.API.DTOs.Responses.Operations
{
    public class VendorMaterialTotalsResponse
    {
        public int VendorID { get; set; }
        public string? VendorName { get; set; }
        public List<VendorMaterialItemResponse> Data { get; set; } = new();
    }
}
