/* =========================================================================
 * MODULE   : ApiResponse<T>
 * DESKRIPSI: Wrapper standar respon JSON API khas .NET (PascalCase).
 * PETUNJUK : Gunakan ApiResponse<T>.Ok(data) atau ApiResponse<T>.Fail(message) secara terpusat.
 * ========================================================================= */
using System;

namespace Shared.Common
{
    // Pembungkus standar respon JSON API (Success, Message, Data, Errors, Timestamp)
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; }
        public object Errors { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;

        // Membuat instance respon API sukses dengan payload data
        public static ApiResponse<T> Ok(T data, string message = "Operasi berhasil")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Errors = null
            };
        }

        // Membuat instance respon API gagal dengan pesan kesalahan
        public static ApiResponse<T> Fail(string message, object errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default,
                Errors = errors
            };
        }
    }
}
