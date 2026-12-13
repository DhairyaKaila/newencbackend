namespace ENC.API.DTOs.Responses.Operations
{
    public class AttachmentResponse
    {
        public int AttachmentID { get; set; }
        public string EntityType { get; set; } = string.Empty;
        public int EntityID { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string FileType { get; set; } = string.Empty;
        public int? UploadedByUserID { get; set; }
        public DateTime? UploadedDate { get; set; }
    }
}