namespace ENC.API.DTOs.Common
{
    public class StoredProcedureResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class StoredProcedureResult<T> : StoredProcedureResult
    {
        public T? Data { get; set; }
    }

    public class StoredProcedureResultWithId : StoredProcedureResult
    {
        public int GeneratedId { get; set; }
    }

    public class MaterialReceiptStoredProcedureResult : StoredProcedureResult
    {
        public int ReceiptID { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}