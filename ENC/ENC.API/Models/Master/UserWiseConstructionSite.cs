namespace ENC.API.Models.Master
{
    public class UserWiseConstructionSite
    {
        public int UserSiteID { get; set; }
        public int UserID { get; set; }
        public int SiteID { get; set; }
        public bool? IsActive { get; set; }
        public int? CreatedByUserID { get; set; }
        public int? ModifiedByUserID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}