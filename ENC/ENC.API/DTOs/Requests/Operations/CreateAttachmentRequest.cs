using System.ComponentModel.DataAnnotations;

namespace ENC.API.DTOs.Requests.Operations
{
    public class CreateAttachmentRequest
    {
        [Required]
        [StringLength(30, MinimumLength = 1)]
        public string EntityType { get; set; } = string.Empty;

        [Required]
        public int EntityID { get; set; }

        [Required]
        [StringLength(255, MinimumLength = 1)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [StringLength(500, MinimumLength = 1)]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        public long FileSize { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string FileType { get; set; } = string.Empty;

        public int? UploadedByUserID { get; set; }
    }
}