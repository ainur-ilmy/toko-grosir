/* =========================================================================
 * MODULE   : ReportDtos
 * DESKRIPSI: DTO Laporan Analitis Keuangan (Laba Rugi, Sales Overview, Cash Flow, Pergerakan Stok) (PascalCase).
 * ========================================================================= */
using System;
using System.Collections.Generic;

namespace Shared.DTOs.Reporting
{
    // DTO Laporan Laba Rugi Toko (Profit & Loss Report)
    public class ProfitLossReportDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalCostOfGoodsSold { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal TotalDiscounts { get; set; }
        public decimal TotalReturns { get; set; }
        public decimal NetProfit { get; set; }
    }

    // DTO Laporan Ringkasan Penjualan (Sales Overview Report)
    public class SalesOverviewReportDto
    {
        public int TotalTransactions { get; set; }
        public decimal TotalGrandTotal { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public decimal TotalReceivables { get; set; }
    }

    // DTO Laporan Umur Piutang (Aging Report)
    public class AgingReportDto
    {
        public long CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalReceivable { get; set; }
        public decimal CurrentAmount { get; set; }
        public decimal Days1To30 { get; set; }
        public decimal Days31To60 { get; set; }
        public decimal Days61To90 { get; set; }
        public decimal DaysOver90 { get; set; }
    }

    // DTO Laporan Pergerakan Stok Barang (Stock Movement Report)
    public class StockMovementReportDto
    {
        public long ItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public decimal InitialStock { get; set; }
        public decimal QtyIn { get; set; }
        public decimal QtyOut { get; set; }
        public decimal FinalStock { get; set; }
    }

    // DTO Laporan Arus Kas (Cash Flow Report)
    public class CashFlowReportDto
    {
        public DateTime Date { get; set; }
        public decimal CashIn { get; set; }
        public decimal CashOut { get; set; }
        public decimal NetCash { get; set; }
    }
}
