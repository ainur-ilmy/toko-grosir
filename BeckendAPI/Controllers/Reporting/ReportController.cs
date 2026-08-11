/* =========================================================================
 * MODULE   : ReportController
 * DESKRIPSI: Controller API Laporan Analitis Keuangan (Laba Rugi, Sales Overview, Aging Report, Pergerakan Stok).
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeckendAPI.Data;
using Shared.Common;
using Shared.DTOs.Reporting;

namespace BeckendAPI.Controllers.Reporting
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/report/profit-loss
        // Laporan Laba Rugi Toko (Profit & Loss Report)
        [HttpGet("profit-loss")]
        public async Task<IActionResult> GetProfitLoss([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var start = startDate ?? DateTime.Today.AddDays(-30);
            var end = endDate ?? DateTime.Today;

            var sales = await _context.Sales
                .Where(s => s.TransactionDate >= start && s.TransactionDate <= end)
                .ToListAsync();

            var totalSales = sales.Sum(s => s.GrandTotal);
            var totalDiscounts = sales.Sum(s => s.DiscountAmount);

            var report = new ProfitLossReportDto
            {
                StartDate = start,
                EndDate = end,
                TotalSales = totalSales,
                TotalCostOfGoodsSold = 0m,
                GrossProfit = totalSales,
                TotalDiscounts = totalDiscounts,
                TotalReturns = 0m,
                NetProfit = totalSales
            };

            return Ok(ApiResponse<ProfitLossReportDto>.Ok(report));
        }

        // GET: api/report/sales-overview
        // Laporan Ringkasan Penjualan (Sales Overview)
        [HttpGet("sales-overview")]
        public async Task<IActionResult> GetSalesOverview([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var start = startDate ?? DateTime.Today.AddDays(-30);
            var end = endDate ?? DateTime.Today;

            var salesQuery = _context.Sales.Where(s => s.TransactionDate >= start && s.TransactionDate <= end);

            var totalCount = await salesQuery.CountAsync();
            var totalGrandTotal = await salesQuery.SumAsync(s => s.GrandTotal);

            var report = new SalesOverviewReportDto
            {
                TotalTransactions = totalCount,
                TotalGrandTotal = totalGrandTotal,
                TotalPaidAmount = totalGrandTotal,
                TotalReceivables = 0m
            };

            return Ok(ApiResponse<SalesOverviewReportDto>.Ok(report));
        }
    }
}
