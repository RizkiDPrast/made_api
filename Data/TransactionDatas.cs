using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using made_api.Classes;

namespace made_api.Data
{
    public class StockOpname : UserTracker
    {

        public ICollection<StockOpnameData> StockOpnameDatas { get; set; }
        public int Id { get; set; }
        public StockOpname()
        {
            StockOpnameDatas = new HashSet<StockOpnameData>();
        }
    }

    //snapshot of stockjournal
    public class StockOpnameData : UserTracker
    {
        public int Id { get; set; }
        public int StockOpnameId { get; set; }
        public int ProductId { get; set; }
        public int UnitId { get; set; }

        public string PurchaseRef { get; set; }
        public int? PurchaseLineId { get; set; }
        public string SaleLineIds { get; set; }
        public string ItemUsageIds { get; set; }
        public decimal StockIn { get; set; }
        public decimal StockOut { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal StockInOut { get; set; }
        public decimal UnitCost { get; set; }
        public DateTime? ExpDate { get; set; }
        [StringLength(100)]
        public string Note { get; set; }
        public virtual PurchaseLine PurchaseLine { get; set; }
        public virtual Unit Unit { get; set; }
        public virtual Product Product { get; set; }

        public virtual StockOpname StockOpname { get; set; }
    }

    // itemusage and saleline should not create new record
    public class StockJournal : UserTracker
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int UnitId { get; set; }
        public string PurchaseRef { get; set; }
        public int? PurchaseLineId { get; set; }
        public string SaleLineIds { get; set; }
        public string ItemUsageIds { get; set; }
        public decimal StockIn { get; set; }
        public decimal StockOut { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal StockInOut { get; set; }
        public decimal UnitCost { get; set; }
        public DateTime? ExpDate { get; set; }
        [StringLength(100)]
        public string Note { get; set; }

        // meaning that stock opname has been done, a copy of valid stocks has been created
        // so if StockInOut = 0, do not display in later stock-opname
        public bool HideZeroStock { get; set; }

        public virtual PurchaseLine PurchaseLine { get; set; }
        public virtual Unit Unit { get; set; }
        public virtual Product Product { get; set; }
    }

    public class Purchase : UserTracker
    {
        public int Id { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string InvoiceNumber { get; set; }

        public decimal TotalQty { get; set; }
        public decimal TotalCost { get; set; }

        public decimal RealCost { get; set; }

        public int? SupplierId { get; set; }
        public string SupplierName { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidAt { get; set; }
        public string AccountCode { get; set; }
        public virtual Supplier Supplier { get; set; }
        public virtual ICollection<PurchaseLine> PurchaseLines { get; set; }

        public Purchase()
        {
            PurchaseLines = new HashSet<PurchaseLine>();

        }
    }

    public class PurchaseLine : UserTracker
    {
        public int Id { get; set; }
        public int PurchaseId { get; set; }
        public int? ProductId { get; set; }
        [Required]
        public string ItemName { get; set; }
        public int UnitId { get; set; }
        public decimal Qty { get; set; }
        public decimal LineCost { get; set; }

        public decimal UnitCost { get; set; }
        public DateTime? ExpDate { get; set; }


        [NotMapped]
        public string CategoryName { get; set; }
        [NotMapped]
        public string UnitName { get; set; }
        [NotMapped]
        public bool ForDeletion { get; set; }

        public virtual Unit Unit { get; set; }
        [JsonIgnore]
        public virtual Purchase Purchase { get; set; }
        [JsonIgnore]
        public virtual Product Product { get; set; }
    }

    public class Sale : UserTracker
    {
        public int Id { get; set; }
        public int? ClientId { get; set; }
        public int? SalesManagerId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string ReceiptCode { get; set; }

        public DateTime SaleDate { get; set; }
        [Range(0, 1000000000)]
        public decimal SubTotal { get; set; }
        [Range(0, 100)]
        public double PercentDiscount { get; set; }
        [Range(0, 1000000000)]
        public decimal MoneyDiscount { get; set; }
        [Range(0, 1000000000)]
        public decimal Total { get; set; }
        [Range(0, 1000000000)]
        public decimal Cash { get; set; }
        [Range(0, 1000000000)]
        public decimal Transfer { get; set; }
        [Range(0, 1000000000)]
        public decimal Deposit { get; set; }
        public EdcType CCEdcType { get; set; }
        [Range(0, 1000000000)]
        public decimal CreditCard { get; set; }
        [Range(0, 1000000000)]
        public decimal CardSurcharge { get; set; }
        public EdcType DCEdcType { get; set; }
        public decimal DebitCard { get; set; }
        [Range(0, 100)]
        public decimal Tax { get; set; }
        [Range(0, 1000000000)]
        public decimal TotalPayment { get; set; }
        [Range(0, 1000000000)]
        public decimal Change { get; set; }

        public string Note { get; set; }

        public bool IsClosed { get; set; }

        public int? OnSiteId { get; set; }

        public bool IsTracked { get; set; }

        public decimal Unpaid { get; set; }
        public int? SaleLineId { get; set; } // if exists then the Unpaid has been paid. No partial paid.
        public string SaleRef { get; set; }

        public string VetNames { get; set; }

        public virtual ICollection<SaleLine> SaleLines { get; set; }

        public virtual ICollection<DepositTransaction> DepositTransactions { get; set; }
        [JsonIgnore]
        public virtual SalesManager SalesManager { get; set; }
        public virtual Client Client { get; set; }
        [JsonIgnore]
        public virtual OnSite OnSite { get; set; }

        [JsonIgnore]
        [ForeignKey("SaleLineId")]
        public virtual SaleLine SaleLine { get; set; }

        public Sale()
        {
            SaleLines = new HashSet<SaleLine>();
            DepositTransactions = new HashSet<DepositTransaction>();

        }

        public decimal TotalCashCardTransferDeposit
        {
            get
            {
                var cc = CreditCard;
                // if (CardSurcharge > 0)
                // {
                //     cc = cc - CardSurcharge;
                // }

                return Cash + Transfer + DebitCard + cc + Deposit;
            }

        }

        public decimal TotalWithDiscount
        {
            get
            {
                return SubTotal - MoneyDiscount -
                    (SubTotal * (decimal)PercentDiscount / 100);
            }
        }

        public decimal TotalWithDiscountTaxSurcharge
        {
            get
            {
                return TotalWithDiscount + (TotalWithDiscount * Tax / 100) + CardSurcharge;
            }
        }

        public decimal DiscountsMoney
        {
            get
            {
                return MoneyDiscount +
                    (SubTotal * (decimal)PercentDiscount / 100);
            }
        }

        public decimal TaxMoney
        {
            get
            {
                return (TotalWithDiscount * Tax / 100) ;
            }
        }


        public void CalculateRealPayment()
        {

            SubTotal = SaleLines.Sum(x => (decimal)x.Qty * x.UnitPrice - x.MoneyDiscount - ((decimal)x.Qty * x.UnitPrice * (decimal)x.PercentDiscount / 100));
            Total = TotalWithDiscountTaxSurcharge;

            Change = TotalCashCardTransferDeposit > Total ?
                TotalCashCardTransferDeposit - Total : 0;

            TotalPayment = TotalCashCardTransferDeposit > Total ?
                Total : TotalCashCardTransferDeposit;

            Unpaid = Total - TotalPayment;
        }
    }

    public class SaleLine : UserTracker
    {
        public int Id { get; set; }
        public int SaleId { get; set; }
        public int? ProductId { get; set; }
        public int? PatientId { get; set; }
        public int UnitId { get; set; }
        [Required]
        public string ItemName { get; set; }

        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Qty { get; set; }


        public double PercentDiscount { get; set; }
        public decimal MoneyDiscount { get; set; }
        public decimal LineTotal { get; set; }

        // this saleline is used to pay debt from previous receipt
        public int? DebtSaleId { get; set; }


        [NotMapped]
        public List<int> ItemUsageIds { get; set; }

        [NotMapped]
        public string UnitName { get; set; }


        public virtual Sale Sale { get; set; }
        public virtual Product Product { get; set; }
        [JsonIgnore]
        public virtual Unit Unit { get; set; }
        [JsonIgnore]
        public virtual Patient Patient { get; set; }
        [JsonIgnore]
        public virtual ICollection<ItemUsage> ItemUsages { get; set; }

        [JsonIgnore]
        [ForeignKey("DebtSaleId")]
        public virtual Sale DebtSale { get; set; }

        public SaleLine()
        {
            ItemUsages = new HashSet<ItemUsage>();
            ItemUsageIds = new List<int>();
        }
        public decimal LineDiscountsMoney {
            get {
                var p = Qty * UnitPrice;
                return MoneyDiscount + (p * (decimal)PercentDiscount / 100);
            }
        }
        public void Calculate()
        {
            var p = Qty * UnitPrice;
            LineTotal = p - MoneyDiscount - (p * (decimal)PercentDiscount / 100);
        }
    }

    public class ItemUsage : UserTracker
    {
        public int Id { get; set; }
        public int? SaleLineId { get; set; }

        public int ClientId { get; set; }
        public int? ProductId { get; set; }
        public int? PatientId { get; set; }
        public int UnitId { get; set; }
        [Required]
        public string ItemName { get; set; }

        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Qty { get; set; }


        public double PercentDiscount { get; set; }
        public decimal MoneyDiscount { get; set; }

        public decimal LineTotal { get; set; }

        public bool TransferedToReceipt { get; set; }


        [JsonIgnore]
        public virtual Sale Sale { get; set; }
        public virtual Product Product { get; set; }
        [JsonIgnore]
        public virtual Unit Unit { get; set; }

        public virtual Client Client { get; set; }
        [JsonIgnore]
        public virtual Patient Patient { get; set; }
        [JsonIgnore]
        public virtual SaleLine SaleLine { get; set; }
    }

    public class SalesManager : UserTracker
    {
        public int Id { get; set; }
        public DateTime ClosingDate { get { return CreatedAt; } }

        public ICollection<Sale> Sales { get; set; }
        public virtual ICollection<DepositTransaction> DepositTransactions { get; set; }
        public virtual ICollection<CashInOut> CashInOuts { get; set; }
        public SalesManager()
        {
            Sales = new HashSet<Sale>();
            DepositTransactions = new HashSet<DepositTransaction>();
            CashInOuts = new HashSet<CashInOut>();
        }
    }

    public enum PaymentType { 
        Tunai = 0,
        DebitCard = 1,
        CreditCard = 2,
        Transfer = 3
    }
    public class DepositTransaction : UserTracker
    {
        public int Id { get; set; }
        public int? SalesManagerId { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string DepositCode { get; set; }
        public int ClientId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        [StringLength(100)]
        public string Note { get; set; }
        public int? SaleId { get; set; }

        public bool IsForBoarding { get; set; }

        public PaymentType PaymentType { get; set; }

        [NotMapped]
        public string ClientName { get; set; }
        [JsonIgnore]
        public virtual SalesManager SalesManager { get; set; }
        [JsonIgnore]
        public virtual Sale Sale { get; set; }
        [JsonIgnore]
        public virtual Client Client { get; set; }
    }

    public class CashInOut : UserTracker
    {
        public int Id { get; set; }
        [BindNever]
        public int? SalesManagerId { get; set; }

        public int? SaleId { get; set; }
        public string SaleCode { get; set; }
        public decimal CashIn { get; set; }
        public decimal CashOut { get; set; }
        [StringLength(100)]
        public string Note { get; set; }

        public string UserId { get; set; } // for cash advance for employee

        [BindNever]
        public bool TransferToSales { get; set; } // when closing, Total CashIn / remaining balance should equal to pettycash 

        [JsonIgnore]
        public virtual SalesManager SalesManager { get; set; }
        [JsonIgnore]
        public virtual Sale Sale { get; set; }

        public virtual ApplicationUser User { get; set; }
    }
}