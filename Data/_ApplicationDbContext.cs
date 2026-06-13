using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
using made_api.Classes;
using made_api.Models;

namespace made_api.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        ILogger<ApplicationDbContext> _logger;
        HttpContext _context;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ILogger<ApplicationDbContext> logger, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _logger = logger;
            _context = httpContextAccessor.HttpContext;
        }

        public virtual DbSet<Client> Client { get; set; }
        public virtual DbSet<AnimalType> AnimalType { get; set; }
        public virtual DbSet<Patient> Patient { get; set; }
        public virtual DbSet<Signalement> Signalement { get; set; }
        public virtual DbSet<AppFile> AppFile { get; set; }
        public virtual DbSet<Vet> Vet { get; set; }
        public virtual DbSet<Assistant> Assistant { get; set; }
        public virtual DbSet<Groomer> Groomer{ get; set; }
        //public virtual DbSet<ClinicFee> ClinicFee { get; set; }
        public virtual DbSet<TotalSale> TotalSale { get; set; }
        public virtual DbSet<OnSite> OnSite { get; set; }
        public virtual DbSet<OnsitePet> OnSitePet { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<Unit> Unit { get; set; }
        public virtual DbSet<ProductUnit> ProductUnit { get; set; }
        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<Supplier> Supplier { get; set; }
        public virtual DbSet<StockOpname> StockOpname { get; set; }
        public virtual DbSet<StockOpnameData> StockOpnameData { get; set; }
        public virtual DbSet<StockJournal> StockJournal { get; set; }
        public virtual DbSet<Sale> Sale { get; set; }
        public virtual DbSet<SaleLine> SaleLine { get; set; }
        public virtual DbSet<Purchase> Purchase { get; set; }
        public virtual DbSet<PurchaseLine> PurchaseLine { get; set; }
        public virtual DbSet<ItemUsage> ItemUsage { get; set; }
        public virtual DbSet<CashInOut> CashInOut { get; set; }
        public virtual DbSet<DepositTransaction> DepositTransaction { get; set; }
        public virtual DbSet<SalesManager> SalesManager { get; set; }

        public virtual DbSet<StockOpnameViewModel> StockOpnameViewModel { get; set; }
        public virtual DbSet<ClientDeposit> ClientDeposit { get; set; }
        public virtual DbSet<Appointment> Appointment { get; set; }
        public virtual DbSet<AppointmentType> AppointmentType { get; set; }
        public virtual DbSet<SignalementNotification> SignalementNotification { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            
            builder.Entity<IdentityRole>(b =>
            {
                b.Property<string>("Id").HasMaxLength(256);
            });

            builder.Entity<ApplicationUser>(b =>
            {
                b.Property<string>("Id").HasMaxLength(256);
            });

            builder.Entity<ApplicationUser>(b =>
            {
                b.Property<string>("Id").HasMaxLength(256);
            });

            //Client
            builder.Entity<Client>(b =>
            {
                b.HasIndex(x => x.IcNumber).IsUnique();
                b.HasIndex(x => x.Code).IsUnique();
            });

            // builder.Entity<DepositTransaction>().HasOne(x => x.Client).WithMany(x => x.DepositTransactions);

            builder.Entity<AppFile>().HasOne(x => x.AvatarUser).WithMany(x => x.Avatars);
            builder.Entity<AppFile>().HasOne(x => x.CreatedByUser).WithMany(x => x.AppFileCreators);
            builder.Entity<AppFile>().HasOne(x => x.ModifiedByUser).WithMany(x => x.AppFileModifiers);

            builder.Entity<AnimalType>().HasIndex(x => x.Name).IsUnique();

            builder.Entity<Sale>().HasMany(x => x.SaleLines).WithOne(x => x.Sale);
            builder.Entity<SaleLine>().HasOne(x => x.DebtSale).WithOne(x => x.SaleLine).HasPrincipalKey<Sale>();

            builder.Entity<Product>().HasIndex(x => x.Sku).IsUnique();
            builder.Entity<Purchase>().HasIndex(x => x.InvoiceNumber).IsUnique();
            builder.Entity<DepositTransaction>().HasIndex(x => x.DepositCode).IsUnique();
            builder.Entity<Sale>().HasIndex(x => x.ReceiptCode).IsUnique();

            builder.Entity<StockOpnameData>(x =>
            {
                x.Property(y => y.StockInOut).HasComputedColumnSql<decimal>("(StockIn - StockOut)");
            });

            builder.Entity<StockJournal>(x =>
            {
                x.Property(y => y.StockInOut).HasComputedColumnSql<decimal>("(StockIn - StockOut)");
            });

            builder.Entity<Vet>(x =>
            {
                x.Property(y => y.ActionName).IsRequired().HasDefaultValue(C.SignalementActions_Outpatient);
                x.HasCheckConstraint("CHK_VALID_SIG_ACTIONS", $"ActionName in ('{C.SignalementActions_Outpatient}','{C.SignalementActions_Inpatient}','{C.SignalementActions_Lab}','{C.SignalementActions_Xray}','{C.SignalementActions_Usg}','{C.SignalementActions_Surgery}')");
            });


        }

        void UpdateTracker()
        {
            try
            {
                var changeset = ChangeTracker.Entries<IUserTracker>();
                if (changeset != null)
                {
                    if (_context == null || _context.User == null)
                    {
                        return;
                    }
                    var userId = _context == null || _context.User == null ? null : _context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    if (userId == null)
                    {
                        return;
                    }
                    var user = this.Users.Where(x => x.Id == userId).Select(x => new { x.Id, x.DisplayName, x.UserName }).FirstOrDefault();
                    if (user == null)
                    {
                        return;
                    }
                    var now = DateTime.Now;

                    var name = user.DisplayName ?? user.UserName;
                    foreach (var entry in changeset.Where(x => x.State != EntityState.Unchanged))
                    {
                        entry.Entity.ModifiedAt = now;
                        entry.Entity.ModifiedBy = userId;
                        entry.Entity.ModifiedByName = name;
                        if (entry.State == EntityState.Added || entry.Entity.CreatedAt == DateTime.MinValue)
                        {
                            if (entry.Entity.CreatedAt == DateTime.MinValue || entry.Entity.CreatedAt == DateTime.MinValue)
                            {
                                entry.Entity.CreatedAt = now;
                            }
                            entry.Entity.CreatedBy = userId;
                            entry.Entity.CreatedByName = name;
                        }
                    }
                }
            }
            catch (Exception e)
            {

                _logger.LogError(e.GetBaseException()?.Message);
                throw;
            }
        }

        public override int SaveChanges()
        {
            UpdateTracker();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default(CancellationToken))
        {
            UpdateTracker();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            UpdateTracker();
            return base.SaveChangesAsync(cancellationToken);
        }

        public static Triggers RawSqlTriggerData() {

            return new Triggers(
                "create trigger UpdateDepositCode_Before_DepositInsert \r\nbefore insert on DepositTransaction for each row\r\nbegin\r\ndeclare yd varchar(10);\r\ndeclare maxCode varchar(25);\r\ndeclare maxNum  int;\r\ndeclare newNum  int;\r\ndeclare prefix varchar(4);\r\ndeclare ln int;\r\nset yd = concat('D', right(YEAR(now()),2),  right(concat('0', month(now())),2));\r\nset maxCode = (select max(depositCode) from deposittransaction where left(depositCode,5) = yd);\r\nif (maxCode is null) then \r\n\tset maxNum  = 0;\r\nelse  \r\n\tset maxNum  = (substring(maxCode,6, length(maxCode)) * 1);\r\nend if;\r\nset newNum  = maxNum  + 1;\r\nif(length(newNum ) > 5) then\r\nset ln = 0;\r\nelse\r\nset ln = 5 - length(newNum);\r\nend if;\r\nset prefix = repeat('0', ln);\r\nset new.depositCode = concat(yd,prefix, newNum );\r\nend;",
                "create trigger UpdateReceiptCode_Before_SalesInsert \r\nbefore insert on Sale for each row\r\nbegin\r\ndeclare yd varchar(10);\r\ndeclare maxCode varchar(25);\r\ndeclare maxNum  int;\r\ndeclare newNum  int;\r\ndeclare prefix varchar(4);\r\ndeclare ln int;\r\nset yd = concat('S', right(YEAR(now()),2),  right(concat('0', month(now())),2));\r\nset maxCode = (select max(ReceiptCode) from Sale where left(ReceiptCode,5) = yd);\r\nif (maxCode is null) then \r\n\tset maxNum  = 0;\r\nelse  \r\n\tset maxNum  = (substring(maxCode,6, length(maxCode)) * 1);\r\nend if;\r\nset newNum  = maxNum  + 1;\r\nif(length(newNum ) > 5) then\r\nset ln = 0;\r\nelse\r\nset ln = 5 - length(newNum);\r\nend if;\r\nset prefix = repeat('0', ln);\r\nset new.ReceiptCode = concat(yd,prefix, newNum );\r\nend;"
            );
        }

        public struct Triggers {
            public string ReceiptTriggerOnSaleAfterInsert { get; }
            public string ReceiptTriggerOnDepositAfterInsert { get; }
            public string UpdateClientPetsCount{ get; }

            public string UpdateClientTotalSpents { get; }

            public string NormalizeClientTotalPetsCount { get; }
            public string NormalizeClientTotaSpent{ get; }

            public string DropTriggers { get; }

            public Triggers(string ReceiptTriggerOnSaleAfterInsert, string ReceiptTriggerOnDepositAfterInsert)
            {
                this.ReceiptTriggerOnSaleAfterInsert = ReceiptTriggerOnSaleAfterInsert;
                this.ReceiptTriggerOnDepositAfterInsert = ReceiptTriggerOnDepositAfterInsert;

                this.UpdateClientPetsCount= @"
    CREATE TRIGGER TRG_UPDATE_CLIENT_PET_COUNT_AFTER_INS
AFTER insert
ON patient FOR EACH row
begin 
	update client set TotalPets = (select ifnull(count(1),0) from patient where clientId = new.ClientId) where id = new.ClientId;
end;
CREATE TRIGGER TRG_UPDATE_CLIENT_PET_COUNT_AFTER_DEL
after DELETE
ON patient FOR EACH row
begin 
	update client set TotalPets = (select ifnull(count(1),0) from patient where clientId = old.ClientId) where id = old.ClientId;
end;
";

                UpdateClientTotalSpents = @"
    CREATE TRIGGER TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_INSERT
after insert
ON sale FOR EACH row
begin 
	update client set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = new.ClientId) where id = new.ClientId;
end;

CREATE TRIGGER TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_UPDATE
after update
ON sale FOR EACH row
begin 
	update client set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = new.ClientId)  where id = new.ClientId;
end;

CREATE TRIGGER TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_DELETE
after delete
ON sale FOR EACH row
begin 
	update client set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = old.ClientId) where id = old.ClientId;
end;

";

                DropTriggers = @"
drop trigger TRG_UPDATE_CLIENT_PET_COUNT_AFTER_INS;
drop trigger TRG_UPDATE_CLIENT_PET_COUNT_BEFORE_DEL;
drop trigger UpdateDepositCode_Before_DepositInsert;
drop trigger UpdateReceiptCode_Before_SalesInsert;
drop trigger TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_INSERT;
drop trigger TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_UPDATE;
drop trigger TRG_UPDATE_CLIENT_TOTAL_SALES_BEFORE_DELETE;
";


                NormalizeClientTotalPetsCount = @"
update client c set TotalPets = (select ifnull(count(1),0) from patient where clientId = c.Id)
";
                NormalizeClientTotaSpent = @"
update client c set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = c.Id)
";
            }
        }
    }
}
