using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Master
{
    public class CreateUserWiseConstructionSiteRequest
    {
        [Required]
        public int UserID { get; set; }

        [Required]
        public int SiteID { get; set; }

        public bool? IsActive { get; set; } = true;
    }
}