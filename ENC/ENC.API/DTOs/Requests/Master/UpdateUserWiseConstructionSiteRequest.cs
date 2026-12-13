using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Master
{
    public class UpdateUserWiseConstructionSiteRequest
    {
        [Required]
        public int UserID { get; set; }

        [Required]
        public int SiteID { get; set; }

        public bool? IsActive { get; set; }
    }
}