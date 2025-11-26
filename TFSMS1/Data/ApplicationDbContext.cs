using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using paymentManager.Models;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Security.Claims;
using TfactoryMng.Model;

namespace paymentManager.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<TripStop> TripStops { get; set; }
        public DbSet<RtList> RtLists { get; set; }
        public DbSet<GrowerLocation> GrowerLocations { get; set; }
        public DbSet<GrowerOrder> GrowerOrders { get; set; } // NEW
        public DbSet<YieldList> YieldLists { get; set; }
        public DbSet<Collector> Collectors { get; set; }
        public DbSet<TripRecord> TripRecords { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<GreenLeafData> GreenLeafData { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Incentive> Incentives { get; set; }
        public DbSet<PaymentHistory> PaymentHistory { get; set; }
        public DbSet<DenaturedTea> DenaturedTeas { get; set; }
        public DbSet<SupplierTotalPaymentRecord> SupplierTotalPaymentRecords { get; set; }

        public DbSet<ClaimEntry> ClaimEntries { get; set; }

        public DbSet<ReturnEntry> TeaReturns { get; set; }


        public DbSet<GreenLeafCollection> GreenLeafCollections { get; set; }

        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<GratisIssue> GratisIssues { get; set; }

        public DbSet<PackedTea> PackedTeas { get; set; }

        public DbSet<SalesCharge> SalesCharges { get; set; }

        public DbSet<SalesEntry> SalesEntries { get; set; } // Now repurposed as Invoice Line Items

        public DbSet<Supplier_> Suppliers_ { get; set; }

        public DbSet<StockLedgerEntry> StockLedgerEntries { get; set; }


        public DbSet<ClaimAdjustment> ClaimAdjustments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PasswordResetToken>()
                .HasOne(prt => prt.User)
                .WithMany()
                .HasForeignKey(prt => prt.UserId);






            modelBuilder.Entity<RtList>(entity =>
            {
                entity.HasKey(e => e.rId);
                entity.Property(e => e.rName).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.rName).IsUnique();
                entity.HasOne(r => r.Collector)
                .WithMany(c => c.Routes)
                .HasForeignKey(r => r.CollectorId)
                .OnDelete(DeleteBehavior.SetNull);
            });


            // NEW: GrowerOrder configuration
            modelBuilder.Entity<GrowerOrder>(entity =>
            {
                entity.HasKey(g => g.GrowerOrderId);
                entity.Property(g => g.GrowerEmail).IsRequired().HasMaxLength(255);
                entity.Property(g => g.CollectorEmail).HasMaxLength(255);
                entity.Property(g => g.TransportMethod).IsRequired().HasMaxLength(50);
                entity.Property(g => g.PaymentMethod).IsRequired().HasMaxLength(50);
                entity.Property(g => g.OrderStatus).IsRequired().HasMaxLength(50);
                entity.Property(g => g.SuperTeaQuantity).HasColumnType("decimal(18,2)");
                entity.Property(g => g.GreenTeaQuantity).HasColumnType("decimal(18,2)");
            });

            // NEW: GrowerLocation configuration  
            modelBuilder.Entity<GrowerLocation>(entity =>
            {
                entity.HasKey(g => g.LocationId);
                entity.Property(g => g.GrowerEmail).IsRequired().HasMaxLength(255);
                entity.Property(g => g.AddressLine1).IsRequired().HasMaxLength(255);
                entity.Property(g => g.AddressLine2).HasMaxLength(255);
                entity.Property(g => g.City).IsRequired().HasMaxLength(100);
                entity.Property(g => g.PostalCode).HasMaxLength(20);
                entity.HasIndex(g => g.GrowerEmail); // Index for faster lookups
            });

            modelBuilder.Entity<YieldList>(entity =>
            {
                entity.HasKey(y => y.yId);
                entity.HasOne(y => y.RtList)
                      .WithMany()
                      .HasForeignKey(y => y.rId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Collector>(entity =>
            {
                entity.HasKey(c => c.CollectorId);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(150);
                entity.HasOne(c => c.Vehicle)
                      .WithOne(v => v.Collector)
                      .HasForeignKey<Vehicle>(v => v.CollectorId);
            });

            modelBuilder.Entity<TripRecord>(entity =>
            {
                entity.HasKey(t => t.TripId);
                entity.HasOne(t => t.Route)
                      .WithMany(r => r.TripRecords)
                      .HasForeignKey(t => t.RouteId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(t => t.Collector)
                      .WithMany(c => c.TripRecords)
                      .HasForeignKey(t => t.CollectorId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(t => t.Stops)
                     .WithOne(ts => ts.TripRecord)
                     .HasForeignKey(ts => ts.TripId)
                     .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.HasKey(v => v.VehicleId);
                entity.HasIndex(v => v.LicensePlate).IsUnique();
                entity.Property(v => v.Volume).HasColumnType("decimal(18, 3)");
                entity.Property(v => v.CollectorId).IsRequired();
            });




            // --- Consolidated Entity Configurations ---
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.SupplierId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                //entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.BankAccount).HasMaxLength(50);
            });

            modelBuilder.Entity<GreenLeafData>(entity =>
            {
                entity.HasKey(e => e.Id);
                // Updated to support both weight types
                entity.Property(e => e.NormalTeaLeafWeight).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.GoldenTipTeaLeafWeight).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                // Keep old Weight column for backward compatibility if needed
                entity.Property(e => e.SupplierId).IsRequired();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(g => g.Supplier)
                    .WithMany(s => s.GreenLeafData)
                    .HasForeignKey(g => g.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.PaymentId);
                // Updated to support both weight types
                entity.Property(e => e.NormalTeaLeafWeight).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.GoldenTipTeaLeafWeight).HasColumnType("decimal(18,2)").IsRequired();
                // Keep old LeafWeight column for backward compatibility if needed
                entity.Property(e => e.Rate).HasColumnType("decimal(18,2)");
                entity.Property(e => e.GrossAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.IncentiveAddition).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.NetAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PaymentMethod).IsRequired().HasMaxLength(20);
                entity.Property(e => e.CreatedBy).HasMaxLength(100);
                entity.Property(e => e.PaymentDate).IsRequired();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(p => p.Supplier)
                    .WithMany(s => s.Payments)
                    .HasForeignKey(p => p.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Incentive>(entity =>
            {
                entity.HasKey(e => e.IncentiveId);
                entity.Property(e => e.QualityBonus).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.LoyaltyBonus).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Month).IsRequired().HasMaxLength(7);
                entity.HasOne(i => i.Supplier)
                    .WithMany(s => s.Incentives)
                    .HasForeignKey(i => i.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PaymentHistory>(entity =>
            {
                entity.HasKey(e => e.HistoryId);
                entity.Property(e => e.PaymentId).IsRequired(false);
                entity.Property(e => e.SupplierId).IsRequired();
                entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Details).HasMaxLength(500);
                entity.Property(e => e.ActionDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(h => h.Payment)
                    .WithMany(p => p.PaymentHistories)
                    .HasForeignKey(h => h.PaymentId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired(false);
            });

            modelBuilder.Entity<DenaturedTea>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TeaGrade).IsRequired().HasMaxLength(50);
                entity.Property(e => e.QuantityKg).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);
                entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Date).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

           

         
            modelBuilder.Entity<SupplierTotalPaymentRecord>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SupplierId).IsRequired();
                entity.Property(e => e.SupplierName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
                entity.Property(e => e.PaymentMethod).HasMaxLength(50);
                entity.Property(e => e.BankAccount).HasMaxLength(50);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(e => e.Supplier)
                    .WithMany()
                    .HasForeignKey(e => e.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ReturnEntry>().ToTable("TeaReturns");
            modelBuilder.Entity<GratisIssue>().ToTable("GratisIssues");

            modelBuilder.Entity<PackedTea>()
                .HasOne(pt => pt.StockLedgerEntry)
                .WithOne(sle => sle.PackedTea)
                .HasForeignKey<StockLedgerEntry>(sle => sle.PackedTeaId)
                .OnDelete(DeleteBehavior.Cascade);

            // StockLedgerEntry to Invoice (One-to-Many: One StockLedgerEntry can have multiple invoices, but each invoice relates to one stock entry)
            modelBuilder.Entity<StockLedgerEntry>()
                .HasOne(sle => sle.Invoice)
                .WithOne(i => i.StockLedgerEntry)
                .HasForeignKey<Invoice>(i => i.StockLedgerEntryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SalesEntry>()
                .HasOne(se => se.Invoice)
                .WithMany(i => i.SalesEntries)
                .HasForeignKey(se => se.InvoiceId)
                .IsRequired(false); // Make it optional for now, as existing SalesEntries might not have InvoiceId yet
            modelBuilder.Entity<SalesCharge>()
                .HasOne(sc => sc.Invoice)
                .WithMany(i => i.SalesCharges)
                .HasForeignKey(sc => sc.InvoiceId)
                .IsRequired(true); // InvoiceId is NOT NULL in SalesCharges table





            // --- Indexes for better performance ---
            modelBuilder.Entity<Payment>(e =>
            {
                e.HasIndex(p => p.PaymentDate).HasDatabaseName("IX_Payment_PaymentDate");
                e.HasIndex(p => p.SupplierId).HasDatabaseName("IX_Payment_SupplierId");
                e.HasIndex(p => p.PaymentMethod).HasDatabaseName("IX_Payment_PaymentMethod");
            });

            modelBuilder.Entity<Incentive>(e =>
            {
                e.HasIndex(i => i.SupplierId).HasDatabaseName("IX_Incentive_SupplierId");
                e.HasIndex(i => i.Month).HasDatabaseName("IX_Incentive_Month");
            });

            modelBuilder.Entity<GreenLeafData>(e =>
            {
                e.HasIndex(g => g.SupplierId).HasDatabaseName("IX_GreenLeafData_SupplierId");
                e.HasIndex(g => g.CreatedDate).HasDatabaseName("IX_GreenLeafData_CreatedDate");
            });

            modelBuilder.Entity<PaymentHistory>(e =>
            {
                e.HasIndex(h => h.PaymentId).HasDatabaseName("IX_PaymentHistory_PaymentId");
                e.HasIndex(h => h.ActionDate).HasDatabaseName("IX_PaymentHistory_ActionDate");
                e.HasIndex(h => h.SupplierId).HasDatabaseName("IX_PaymentHistory_SupplierId");
            });

            modelBuilder.Entity<SupplierTotalPaymentRecord>(e =>
            {
                e.HasIndex(s => s.SupplierId).HasDatabaseName("IX_SupplierTotalPaymentRecord_SupplierId");
                e.HasIndex(s => s.Status).HasDatabaseName("IX_SupplierTotalPaymentRecord_Status");
            });


            modelBuilder.Entity<PackedTea>()
                .Property(pt => pt.InitialWeightKg)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<StockLedgerEntry>()
                .Property(sle => sle.CurrentWeightKg)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Invoice>()
                .Property(i => i.SoldPricePerKg)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Invoice>()
                .Property(i => i.TotalAmount)
                .HasColumnType("decimal(18,2)");

        }
    }
}
