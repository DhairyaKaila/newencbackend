namespace ENC.API.Models.Master
{
    public class Material
    {
        public int MaterialID { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public bool? IsActive { get; set; }
        public int? CreatedByUserID { get; set; }
        public int? ModifiedByUserID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int TotalCount { get; set; }
    }
}