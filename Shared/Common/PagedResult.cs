/* =========================================================================
 * MODULE   : PagedResult<T>
 * DESKRIPSI: Model pembungkus daftar data terpaginasi khas .NET (PascalCase).
 * PETUNJUK : Gunakan PagedResult<T> saat menyajikan daftar data dengan total halaman & total record.
 * ========================================================================= */
using System;
using System.Collections.Generic;

namespace Shared.Common
{
    // DTO pembungkus daftar data terpaginasi
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
