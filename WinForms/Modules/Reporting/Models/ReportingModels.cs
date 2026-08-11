/* =========================================================================
 * MODULE   : ReportingModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TokoGrosirDesktop.Modules.Reporting.Models
{
    public class ProfitLossFinancials
    {
        [JsonPropertyName("total_sales_subtotal")]
        public decimal TotalSalesSubtotal { get; set; }

        [JsonPropertyName("total_discounts_given")]
        public decimal TotalDiscountsGiven { get; set; }

        [JsonPropertyName("total_net_sales")]
        public decimal TotalNetSales { get; set; }

        [JsonPropertyName("total_cost_of_goods_sold_hpp")]
        public decimal TotalCostOfGoodsSoldHpp { get; set; }

        [JsonPropertyName("gross_profit_laba_kotor")]
        public decimal GrossProfitLabaKotor { get; set; }

        [JsonPropertyName("profit_margin_percentage")]
        public decimal ProfitMarginPercentage { get; set; }
    }

    public class ProfitLossReportModel
    {
        [JsonPropertyName("financials")]
        public ProfitLossFinancials Financials { get; set; }

        [JsonPropertyName("gross_sales")]
        public decimal GrossSales { get; set; }

        public decimal GrossSalesDisplay => Financials?.TotalSalesSubtotal ?? GrossSales;
        public decimal NetSalesDisplay => Financials?.TotalNetSales ?? GrossSales;
        public decimal CogsDisplay => Financials?.TotalCostOfGoodsSoldHpp ?? 0;
        public decimal GrossProfitDisplay => Financials?.GrossProfitLabaKotor ?? 0;
        public decimal GrossMarginDisplay => Financials?.ProfitMarginPercentage ?? 0;
    }

    public class SalesOverviewItemModel
    {
        [JsonPropertyName("date")]
        public string Date { get; set; }

        [JsonPropertyName("total_transactions")]
        public int TotalTransactions { get; set; }

        [JsonPropertyName("total_omset")]
        public decimal TotalOmset { get; set; }
    }

    public class SalesReportSummaryModel
    {
        [JsonPropertyName("total_sales_amount")]
        public decimal TotalSalesAmount { get; set; }

        [JsonPropertyName("total_transactions")]
        public int TotalTransactions { get; set; }

        [JsonPropertyName("cash_sales")]
        public decimal CashSales { get; set; }

        [JsonPropertyName("credit_sales")]
        public decimal CreditSales { get; set; }
    }

    public class AgingItemModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("customer_name")]
        public string CustomerName { get; set; }

        [JsonPropertyName("supplier_name")]
        public string SupplierName { get; set; }

        [JsonPropertyName("due_date")]
        public string DueDate { get; set; }

        [JsonPropertyName("remaining_amount")]
        public decimal RemainingAmount { get; set; }

        [JsonPropertyName("days_to_due")]
        public int DaysToDue { get; set; }

        [JsonPropertyName("aging_category")]
        public string AgingCategory { get; set; }
    }

    public class AgingReportModel
    {
        [JsonPropertyName("receivables_piutang")]
        public List<AgingItemModel> Receivables { get; set; }

        [JsonPropertyName("payables_utang")]
        public List<AgingItemModel> Payables { get; set; }

        [JsonPropertyName("bucket_0_30")]
        public decimal Bucket0To30 { get; set; }

        [JsonPropertyName("bucket_31_60")]
        public decimal Bucket31To60 { get; set; }

        [JsonPropertyName("bucket_61_90")]
        public decimal Bucket61To90 { get; set; }

        [JsonPropertyName("bucket_over_90")]
        public decimal BucketOver90 { get; set; }

        [JsonPropertyName("total_outstanding")]
        public decimal TotalOutstanding { get; set; }
    }

    public class ItemMovementReportModel
    {
        [JsonPropertyName("item_code")]
        public string ItemCode { get; set; }

        [JsonPropertyName("item_name")]
        public string ItemName { get; set; }

        [JsonPropertyName("total_qty_sold_base_unit")]
        public decimal TotalQtySoldBaseUnit { get; set; }

        [JsonPropertyName("total_qty_sold")]
        public decimal TotalQtySold { get; set; }

        public decimal QtySoldDisplay => TotalQtySoldBaseUnit != 0 ? TotalQtySoldBaseUnit : TotalQtySold;

        [JsonPropertyName("total_turnover_amount")]
        public decimal TotalTurnoverAmount { get; set; }

        [JsonPropertyName("movement_category")]
        public string MovementCategory { get; set; }
    }

    public class StockMovementReportWrapper
    {
        [JsonPropertyName("fast_moving")]
        public List<ItemMovementReportModel> FastMoving { get; set; }

        [JsonPropertyName("slow_moving")]
        public List<ItemMovementReportModel> SlowMoving { get; set; }
    }

    public class CashFlowMethodItemModel
    {
        [JsonPropertyName("method_name")]
        public string MethodName { get; set; }

        [JsonPropertyName("received")]
        public decimal Received { get; set; }

        [JsonPropertyName("spent")]
        public decimal Spent { get; set; }

        [JsonPropertyName("net_flow")]
        public decimal NetFlow { get; set; }
    }

    public class CashFlowReportModel
    {
        [JsonPropertyName("flows")]
        public List<CashFlowMethodItemModel> Flows { get; set; }

        [JsonPropertyName("cash_inflow")]
        public decimal CashInflow { get; set; }

        [JsonPropertyName("cash_outflow")]
        public decimal CashOutflow { get; set; }

        [JsonPropertyName("net_cash_flow")]
        public decimal NetCashFlow { get; set; }
    }
}
