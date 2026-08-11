/* =========================================================================
 * MODULE   : SaleController
 * DESKRIPSI: Controller API Riwayat Penjualan Faktur Kasir & Piutang Pelanggan (Receivables).
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeckendAPI.Data;
using BeckendAPI.Entities;
using Shared.Common;
using Shared.DTOs.Sales;
using Shared.Enums;

namespace BeckendAPI.Controllers.Sales
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SaleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SaleController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/sale
        // Mengambil daftar riwayat faktur penjualan terpaginasi
        [HttpGet]
        public async Task<IActionResult> GetSales([FromQuery] string search, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
        {
            var query = _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.CreatedByUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(sale => sale.InvoiceNumber.ToLower().Contains(s) ||
                                            (sale.Customer != null && sale.Customer.Name.ToLower().Contains(s)));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SaleDto
                {
                    Id = s.Id,
                    InvoiceNumber = s.InvoiceNumber,
                    TransactionDate = s.TransactionDate,
                    CustomerId = s.CustomerId,
                    CustomerName = s.Customer != null ? s.Customer.Name : "Pelanggan Umum",
                    TotalAmount = s.TotalAmount,
                    DiscountAmount = s.DiscountAmount,
                    GrandTotal = s.GrandTotal,
                    Status = s.Status.ToString().ToUpper(),
                    PaymentStatus = s.PaymentStatus.ToString().ToUpper(),
                    DueDate = s.DueDate,
                    CreatedByName = s.CreatedByUser != null ? s.CreatedByUser.Name : "Kasir"
                })
                .ToListAsync();

            var result = new PagedResult<SaleDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            return Ok(ApiResponse<PagedResult<SaleDto>>.Ok(result));
        }

        // GET: api/sale/receivables
        // Mengambil daftar tagihan piutang pelanggan (Customer Receivables)
        [HttpGet("receivables")]
        public async Task<IActionResult> GetReceivables([FromQuery] long? customerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
        {
            var query = _context.CustomerReceivables
                .Include(r => r.Customer)
                .Include(r => r.Sale)
                .Where(r => r.Status != PaymentStatus.Paid)
                .AsQueryable();

            if (customerId.HasValue)
            {
                query = query.Where(r => r.CustomerId == customerId.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(r => r.DueDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new CustomerReceivableDto
                {
                    Id = r.Id,
                    CustomerId = r.CustomerId,
                    CustomerName = r.Customer.Name,
                    SaleId = r.SaleId,
                    InvoiceNumber = r.Sale.InvoiceNumber,
                    TotalAmount = r.TotalAmount,
                    RemainingAmount = r.RemainingAmount,
                    DueDate = r.DueDate,
                    Status = r.Status.ToString().ToUpper()
                })
                .ToListAsync();

            var result = new PagedResult<CustomerReceivableDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            return Ok(ApiResponse<PagedResult<CustomerReceivableDto>>.Ok(result));
        }

        // POST: api/sale/receivables/pay
        // Pembayaran Cicilan / Pelunasan Piutang Pelanggan
        [HttpPost("receivables/pay")]
        public async Task<IActionResult> PayReceivable([FromBody] ReceivablePaymentDto dto)
        {
            if (dto == null || dto.ReceivableId <= 0 || dto.AmountPaid <= 0)
            {
                return BadRequest(ApiResponse<object>.Fail("ReceivableId dan nominal pembayaran wajib diisi."));
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(userIdClaim, out var userId);

            var receivable = await _context.CustomerReceivables
                .Include(r => r.Sale)
                .FirstOrDefaultAsync(r => r.Id == dto.ReceivableId);

            if (receivable == null)
            {
                return NotFound(ApiResponse<object>.Fail("Tagihan piutang tidak ditemukan."));
            }

            receivable.RemainingAmount = Math.Max(0m, receivable.RemainingAmount - dto.AmountPaid);
            if (receivable.RemainingAmount == 0m)
            {
                receivable.Status = PaymentStatus.Paid;
                if (receivable.Sale != null)
                {
                    receivable.Sale.PaymentStatus = PaymentStatus.Paid;
                }
            }
            else
            {
                receivable.Status = PaymentStatus.Partial;
                if (receivable.Sale != null)
                {
                    receivable.Sale.PaymentStatus = PaymentStatus.Partial;
                }
            }

            // Catat Bukti Pembayaran Cicilan Piutang
            var payNumber = $"PAY-RCV-{DateTime.Today:yyyyMMdd}-{DateTime.Now.Ticks % 10000:D4}";
            _context.SalesPayments.Add(new SalesPayment
            {
                PaymentNumber = payNumber,
                SalesId = receivable.SaleId,
                PaymentMethodId = dto.PaymentMethodId > 0 ? dto.PaymentMethodId : 1,
                PaidAt = DateTime.Now,
                AmountPaid = dto.AmountPaid,
                ChangeAmount = 0m,
                Notes = dto.Notes ?? "Pembayaran cicilan piutang",
                CreatedBy = userId > 0 ? userId : (long?)null,
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok("Pembayaran cicilan piutang berhasil disimpan.", "Sukses"));
        }
    }
}
