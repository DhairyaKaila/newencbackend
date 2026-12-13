namespace ENC.API.DTOs.Responses.Operations
{
    public class MaterialConsumptionResponse
    {
        public int ConsumptionID { get; set; }
        public string ConsumptionNumber { get; set; } = string.Empty;
        public DateOnly ConsumptionDate { get; set; }
        public int SiteID { get; set; }
        public int MaterialID { get; set; }
        public int? WorkTypeID { get; set; }
        public decimal Quantity { get; set; }
        public string? Remarks { get; set; }
        public bool? IsApproved { get; set; }
        public int? ApprovedByUserID { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? CreatedByUserID { get; set; }
        public int? ModifiedByUserID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}