namespace QLSV01API.Models
{
    /// <summary>
    /// Quy chuẩn thông điệp trả về thống nhất cho mọi API (Code / Message / Detail / Data).
    /// </summary>
    public class ApiResponse<T>
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public string Detail { get; set; }
        public T Data { get; set; }
    }
}
