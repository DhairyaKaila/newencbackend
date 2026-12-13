namespace ENC.API.DTOs.Responses.Master
{
    public class MaterialResponse
    {
        public int MaterialID { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public string? Remark { get; set; }
        public string? Category { get; set; }
        public bool? IsActive { get; set; }
        public int? CreatedByUserID { get; set; }
        public int? ModifiedByUserID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}