using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

namespace made_api.Migrations
{
    public partial class trxData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientDeposit",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true),
                    CustomerData = table.Column<string>(nullable: true),
                    Balance = table.Column<decimal>(nullable: false),
                    LastNote = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientDeposit", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SalesManager",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesManager", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesManager_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesManager_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockOpname",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockOpname", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockOpname_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockOpname_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockOpnameViewModel",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ProductId = table.Column<int>(nullable: false),
                    UnitId = table.Column<int>(nullable: false),
                    PetshopProduct = table.Column<bool>(nullable: false),
                    CategoryName = table.Column<string>(nullable: true),
                    ProductName = table.Column<string>(nullable: true),
                    UnitName = table.Column<string>(nullable: true),
                    Qty = table.Column<int>(nullable: false),
                    MinimumQty = table.Column<int>(nullable: false),
                    PurchasingPrice = table.Column<decimal>(nullable: false),
                    SellingPrice = table.Column<decimal>(nullable: false),
                    ExpDate = table.Column<DateTime>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: true),
                    LastNote = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockOpnameViewModel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Supplier",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    Name = table.Column<string>(maxLength: 50, nullable: false),
                    Phones = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Address = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Supplier_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Supplier_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Unit",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Unit", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sale",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    ClientId = table.Column<int>(nullable: true),
                    SalesManagerId = table.Column<int>(nullable: true),
                    ReceiptCode = table.Column<string>(nullable: true),
                    SaleDate = table.Column<DateTime>(nullable: false),
                    SubTotal = table.Column<decimal>(nullable: false),
                    PercentDiscount = table.Column<double>(nullable: false),
                    MoneyDiscount = table.Column<decimal>(nullable: false),
                    Total = table.Column<decimal>(nullable: false),
                    Cash = table.Column<decimal>(nullable: false),
                    Transfer = table.Column<decimal>(nullable: false),
                    Deposit = table.Column<decimal>(nullable: false),
                    CCEdcType = table.Column<int>(nullable: false),
                    CreditCard = table.Column<decimal>(nullable: false),
                    CardSurcharge = table.Column<decimal>(nullable: false),
                    DCEdcType = table.Column<int>(nullable: false),
                    DebitCard = table.Column<decimal>(nullable: false),
                    Tax = table.Column<decimal>(nullable: false),
                    TotalPayment = table.Column<decimal>(nullable: false),
                    Change = table.Column<decimal>(nullable: false),
                    Note = table.Column<string>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: false),
                    OnSiteId = table.Column<int>(nullable: true),
                    IsTracked = table.Column<bool>(nullable: false),
                    Unpaid = table.Column<decimal>(nullable: false),
                    SaleLineId = table.Column<int>(nullable: true),
                    SaleRef = table.Column<string>(nullable: true),
                    VetNames = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sale", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sale_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sale_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sale_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sale_OnSite_OnSiteId",
                        column: x => x.OnSiteId,
                        principalTable: "OnSite",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sale_SalesManager_SalesManagerId",
                        column: x => x.SalesManagerId,
                        principalTable: "SalesManager",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Purchase",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    PurchaseDate = table.Column<DateTime>(nullable: false),
                    InvoiceNumber = table.Column<string>(nullable: true),
                    TotalQty = table.Column<decimal>(nullable: false),
                    TotalCost = table.Column<decimal>(nullable: false),
                    RealCost = table.Column<decimal>(nullable: false),
                    SupplierId = table.Column<int>(nullable: true),
                    SupplierName = table.Column<string>(nullable: true),
                    IsPaid = table.Column<bool>(nullable: false),
                    PaidAt = table.Column<DateTime>(nullable: true),
                    AccountCode = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Purchase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Purchase_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Purchase_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Purchase_Supplier_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    Sku = table.Column<string>(maxLength: 25, nullable: true),
                    Name = table.Column<string>(maxLength: 100, nullable: false),
                    UnitId = table.Column<int>(nullable: false),
                    CategoryId = table.Column<int>(nullable: true),
                    PurchasingPrice = table.Column<decimal>(nullable: false),
                    NetPrice = table.Column<decimal>(nullable: false),
                    Markup = table.Column<decimal>(nullable: false),
                    MarkupPercent = table.Column<decimal>(nullable: false),
                    Discount = table.Column<decimal>(nullable: false),
                    DiscountPercent = table.Column<decimal>(nullable: false),
                    ProductionCost = table.Column<decimal>(nullable: false),
                    SellingPrice = table.Column<decimal>(nullable: false),
                    Qty = table.Column<decimal>(nullable: false),
                    TrackInventory = table.Column<bool>(nullable: false),
                    MinimumQty = table.Column<int>(nullable: false),
                    PetShopProduct = table.Column<bool>(nullable: false),
                    ProductGroup = table.Column<string>(nullable: true),
                    Discontinued = table.Column<bool>(nullable: false),
                    Notes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Product_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Product_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Product_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Product_Unit_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Unit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CashInOut",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    SalesManagerId = table.Column<int>(nullable: true),
                    SaleId = table.Column<int>(nullable: true),
                    SaleCode = table.Column<string>(nullable: true),
                    CashIn = table.Column<decimal>(nullable: false),
                    CashOut = table.Column<decimal>(nullable: false),
                    Note = table.Column<string>(maxLength: 100, nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    TransferToSales = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashInOut", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CashInOut_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CashInOut_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CashInOut_Sale_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CashInOut_SalesManager_SalesManagerId",
                        column: x => x.SalesManagerId,
                        principalTable: "SalesManager",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CashInOut_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DepositTransaction",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    SalesManagerId = table.Column<int>(nullable: true),
                    DepositCode = table.Column<string>(nullable: true),
                    ClientId = table.Column<int>(nullable: false),
                    Debit = table.Column<decimal>(nullable: false),
                    Credit = table.Column<decimal>(nullable: false),
                    Note = table.Column<string>(maxLength: 100, nullable: true),
                    SaleId = table.Column<int>(nullable: true),
                    IsForBoarding = table.Column<bool>(nullable: false),
                    PaymentType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepositTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepositTransaction_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DepositTransaction_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DepositTransaction_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DepositTransaction_Sale_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DepositTransaction_SalesManager_SalesManagerId",
                        column: x => x.SalesManagerId,
                        principalTable: "SalesManager",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductUnit",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ProductId = table.Column<int>(nullable: false),
                    UnitId = table.Column<int>(nullable: false),
                    UnitName = table.Column<string>(nullable: false),
                    BaseUnitId = table.Column<int>(nullable: false),
                    ToBaseMultiplier = table.Column<decimal>(nullable: false),
                    UnitPrice = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUnit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductUnit_Unit_BaseUnitId",
                        column: x => x.BaseUnitId,
                        principalTable: "Unit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductUnit_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductUnit_Unit_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Unit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseLine",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    PurchaseId = table.Column<int>(nullable: false),
                    ProductId = table.Column<int>(nullable: true),
                    ItemName = table.Column<string>(nullable: false),
                    UnitId = table.Column<int>(nullable: false),
                    Qty = table.Column<decimal>(nullable: false),
                    LineCost = table.Column<decimal>(nullable: false),
                    UnitCost = table.Column<decimal>(nullable: false),
                    ExpDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseLine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseLine_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseLine_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseLine_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseLine_Purchase_PurchaseId",
                        column: x => x.PurchaseId,
                        principalTable: "Purchase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseLine_Unit_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Unit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SaleLine",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    SaleId = table.Column<int>(nullable: false),
                    ProductId = table.Column<int>(nullable: true),
                    PatientId = table.Column<int>(nullable: true),
                    UnitId = table.Column<int>(nullable: false),
                    ItemName = table.Column<string>(nullable: false),
                    Category = table.Column<string>(nullable: true),
                    UnitPrice = table.Column<decimal>(nullable: false),
                    UnitCost = table.Column<decimal>(nullable: false),
                    Qty = table.Column<decimal>(nullable: false),
                    PercentDiscount = table.Column<double>(nullable: false),
                    MoneyDiscount = table.Column<decimal>(nullable: false),
                    LineTotal = table.Column<decimal>(nullable: false),
                    DebtSaleId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleLine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleLine_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleLine_Sale_DebtSaleId",
                        column: x => x.DebtSaleId,
                        principalTable: "Sale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleLine_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleLine_Patient_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleLine_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleLine_Sale_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SaleLine_Unit_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Unit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockJournal",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    ProductId = table.Column<int>(nullable: false),
                    UnitId = table.Column<int>(nullable: false),
                    PurchaseRef = table.Column<string>(nullable: true),
                    PurchaseLineId = table.Column<int>(nullable: true),
                    SaleLineIds = table.Column<string>(nullable: true),
                    ItemUsageIds = table.Column<string>(nullable: true),
                    StockIn = table.Column<decimal>(nullable: false),
                    StockOut = table.Column<decimal>(nullable: false),
                    StockInOut = table.Column<decimal>(nullable: false, computedColumnSql: "(StockIn - StockOut)"),
                    UnitCost = table.Column<decimal>(nullable: false),
                    ExpDate = table.Column<DateTime>(nullable: true),
                    Note = table.Column<string>(maxLength: 100, nullable: true),
                    HideZeroStock = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockJournal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockJournal_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockJournal_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockJournal_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockJournal_PurchaseLine_PurchaseLineId",
                        column: x => x.PurchaseLineId,
                        principalTable: "PurchaseLine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockJournal_Unit_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Unit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockOpnameData",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    StockOpnameId = table.Column<int>(nullable: false),
                    ProductId = table.Column<int>(nullable: false),
                    UnitId = table.Column<int>(nullable: false),
                    PurchaseRef = table.Column<string>(nullable: true),
                    PurchaseLineId = table.Column<int>(nullable: true),
                    SaleLineIds = table.Column<string>(nullable: true),
                    ItemUsageIds = table.Column<string>(nullable: true),
                    StockIn = table.Column<decimal>(nullable: false),
                    StockOut = table.Column<decimal>(nullable: false),
                    StockInOut = table.Column<decimal>(nullable: false, computedColumnSql: "(StockIn - StockOut)"),
                    UnitCost = table.Column<decimal>(nullable: false),
                    ExpDate = table.Column<DateTime>(nullable: true),
                    Note = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockOpnameData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockOpnameData_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockOpnameData_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockOpnameData_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockOpnameData_PurchaseLine_PurchaseLineId",
                        column: x => x.PurchaseLineId,
                        principalTable: "PurchaseLine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockOpnameData_StockOpname_StockOpnameId",
                        column: x => x.StockOpnameId,
                        principalTable: "StockOpname",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockOpnameData_Unit_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Unit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemUsage",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    SaleLineId = table.Column<int>(nullable: true),
                    ClientId = table.Column<int>(nullable: false),
                    ProductId = table.Column<int>(nullable: true),
                    PatientId = table.Column<int>(nullable: true),
                    UnitId = table.Column<int>(nullable: false),
                    ItemName = table.Column<string>(nullable: false),
                    Category = table.Column<string>(nullable: true),
                    UnitPrice = table.Column<decimal>(nullable: false),
                    Qty = table.Column<decimal>(nullable: false),
                    PercentDiscount = table.Column<double>(nullable: false),
                    MoneyDiscount = table.Column<decimal>(nullable: false),
                    LineTotal = table.Column<decimal>(nullable: false),
                    TransferedToReceipt = table.Column<bool>(nullable: false),
                    SaleId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemUsage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemUsage_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemUsage_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemUsage_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemUsage_Patient_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemUsage_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemUsage_Sale_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemUsage_SaleLine_SaleLineId",
                        column: x => x.SaleLineId,
                        principalTable: "SaleLine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemUsage_Unit_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Unit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CashInOut_CreatedBy",
                table: "CashInOut",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_CashInOut_ModifiedBy",
                table: "CashInOut",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_CashInOut_SaleId",
                table: "CashInOut",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_CashInOut_SalesManagerId",
                table: "CashInOut",
                column: "SalesManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_CashInOut_UserId",
                table: "CashInOut",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositTransaction_ClientId",
                table: "DepositTransaction",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositTransaction_CreatedBy",
                table: "DepositTransaction",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_DepositTransaction_ModifiedBy",
                table: "DepositTransaction",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_DepositTransaction_SaleId",
                table: "DepositTransaction",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_DepositTransaction_SalesManagerId",
                table: "DepositTransaction",
                column: "SalesManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUsage_ClientId",
                table: "ItemUsage",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUsage_CreatedBy",
                table: "ItemUsage",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUsage_ModifiedBy",
                table: "ItemUsage",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUsage_PatientId",
                table: "ItemUsage",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUsage_ProductId",
                table: "ItemUsage",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUsage_SaleId",
                table: "ItemUsage",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUsage_SaleLineId",
                table: "ItemUsage",
                column: "SaleLineId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUsage_UnitId",
                table: "ItemUsage",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_CategoryId",
                table: "Product",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_CreatedBy",
                table: "Product",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Product_ModifiedBy",
                table: "Product",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Product_UnitId",
                table: "Product",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnit_BaseUnitId",
                table: "ProductUnit",
                column: "BaseUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnit_ProductId",
                table: "ProductUnit",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnit_UnitId",
                table: "ProductUnit",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_CreatedBy",
                table: "Purchase",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_ModifiedBy",
                table: "Purchase",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_SupplierId",
                table: "Purchase",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseLine_CreatedBy",
                table: "PurchaseLine",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseLine_ModifiedBy",
                table: "PurchaseLine",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseLine_ProductId",
                table: "PurchaseLine",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseLine_PurchaseId",
                table: "PurchaseLine",
                column: "PurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseLine_UnitId",
                table: "PurchaseLine",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_ClientId",
                table: "Sale",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_CreatedBy",
                table: "Sale",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_ModifiedBy",
                table: "Sale",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_OnSiteId",
                table: "Sale",
                column: "OnSiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_SalesManagerId",
                table: "Sale",
                column: "SalesManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_CreatedBy",
                table: "SaleLine",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_DebtSaleId",
                table: "SaleLine",
                column: "DebtSaleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_ModifiedBy",
                table: "SaleLine",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_PatientId",
                table: "SaleLine",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_ProductId",
                table: "SaleLine",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_SaleId",
                table: "SaleLine",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_UnitId",
                table: "SaleLine",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesManager_CreatedBy",
                table: "SalesManager",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SalesManager_ModifiedBy",
                table: "SalesManager",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockJournal_CreatedBy",
                table: "StockJournal",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockJournal_ModifiedBy",
                table: "StockJournal",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockJournal_ProductId",
                table: "StockJournal",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockJournal_PurchaseLineId",
                table: "StockJournal",
                column: "PurchaseLineId");

            migrationBuilder.CreateIndex(
                name: "IX_StockJournal_UnitId",
                table: "StockJournal",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOpname_CreatedBy",
                table: "StockOpname",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockOpname_ModifiedBy",
                table: "StockOpname",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockOpnameData_CreatedBy",
                table: "StockOpnameData",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockOpnameData_ModifiedBy",
                table: "StockOpnameData",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockOpnameData_ProductId",
                table: "StockOpnameData",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOpnameData_PurchaseLineId",
                table: "StockOpnameData",
                column: "PurchaseLineId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOpnameData_StockOpnameId",
                table: "StockOpnameData",
                column: "StockOpnameId");

            migrationBuilder.CreateIndex(
                name: "IX_StockOpnameData_UnitId",
                table: "StockOpnameData",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_CreatedBy",
                table: "Supplier",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_ModifiedBy",
                table: "Supplier",
                column: "ModifiedBy");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CashInOut");

            migrationBuilder.DropTable(
                name: "ClientDeposit");

            migrationBuilder.DropTable(
                name: "DepositTransaction");

            migrationBuilder.DropTable(
                name: "ItemUsage");

            migrationBuilder.DropTable(
                name: "ProductUnit");

            migrationBuilder.DropTable(
                name: "StockJournal");

            migrationBuilder.DropTable(
                name: "StockOpnameData");

            migrationBuilder.DropTable(
                name: "StockOpnameViewModel");

            migrationBuilder.DropTable(
                name: "SaleLine");

            migrationBuilder.DropTable(
                name: "PurchaseLine");

            migrationBuilder.DropTable(
                name: "StockOpname");

            migrationBuilder.DropTable(
                name: "Sale");

            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "Purchase");

            migrationBuilder.DropTable(
                name: "SalesManager");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "Unit");

            migrationBuilder.DropTable(
                name: "Supplier");
        }
    }
}
