namespace ENC.API.DTOs.Responses.Master
{
    public class WorkTypeResponse
    {
        public int WorkTypeID { get; set; }
        public string WorkTypeName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
        public int? CreatedByUserID { get; set; }
        public int? ModifiedByUserID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}