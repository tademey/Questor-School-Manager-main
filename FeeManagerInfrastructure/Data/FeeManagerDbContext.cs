using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FeeManagerDomain.Students;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Grades;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Identity;
using FeeManagerDomain.Tenancy;
using FeeManagerDomain.StudentServices;
using FeeManagerDomain.Common.Messaging;
using FeeManagerDomain.Common;
using FeeManagerDomain.Staff;
using FeeManagerDomain.Examinations;
using FeeManagerDomain.Examinations.Attendance;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerInfrastructure.Data
{
    public class FeeManagerDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int, 
        IdentityUserClaim<int>, ApplicationUserRole, IdentityUserLogin<int>, 
        IdentityRoleClaim<int>, IdentityUserToken<int>>
    {
        private readonly ITenantContext? _tenantContext;
        private readonly IPublisher? _publisher;

        // Used by EF Core design-time tooling (migrations)
        public FeeManagerDbContext(DbContextOptions<FeeManagerDbContext> options) : base(options) { }

        // Used by the application at runtime — ITenantContext + IPublisher injected by DI
        public FeeManagerDbContext(
            DbContextOptions<FeeManagerDbContext> options,
            ITenantContext tenantContext,
            IPublisher publisher) : base(options)
        {
            _tenantContext = tenantContext;
            _publisher = publisher;
        }

        /// <summary>
        /// Saves all changes and then dispatches any domain events raised by tracked aggregates.
        /// Order: collect events → base.SaveChangesAsync (persist) → publish events → clear events.
        /// </summary>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Collect domain events from all tracked aggregate roots before saving
            var aggregates = ChangeTracker.Entries<IAggregateRoot>()
                .Where(e => e.Entity.DomainEvents.Any())
                .Select(e => e.Entity)
                .ToList();

            var domainEvents = aggregates
                .SelectMany(a => a.DomainEvents)
                .ToList();

            // Persist first — events reflect committed state
            var result = await base.SaveChangesAsync(cancellationToken);

            // Clear BEFORE publishing so re-entrant SaveChangesAsync calls (from event handlers)
            // do not re-collect and re-dispatch the same events.
            foreach (var aggregate in aggregates)
                aggregate.ClearDomainEvents();

            // Dispatch events only if a publisher is available (not available during migrations/seeding)
            if (_publisher != null)
            {
                foreach (var domainEvent in domainEvents)
                    await _publisher.Publish(domainEvent, cancellationToken);
            }

            return result;
        }

        // Multi-tenancy
        public DbSet<Tenant> Tenants { get; set; } = null!;
        public DbSet<Student> Students { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Level> Levels { get; set; }
        public DbSet<AcademicYear> AcademicYears { get; set; }
        public DbSet<AcademicTerm> AcademicTerms { get; set; }
        public DbSet<BillItem> BillItems { get; set; }
        public DbSet<BillSchedule> BillSchedules { get; set; }
        public DbSet<StudentAccount> StudentAccounts { get; set; }
        public DbSet<BillPaymentLine> BillPaymentLines { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Refund> Refunds { get; set; }
        public DbSet<FeeWaiver> FeeWaivers { get; set; }
        public DbSet<BalanceCarryForward> BalanceCarryForwards { get; set; }
        public DbSet<FinancialTransaction> FinancialTransactions { get; set; }
        
        // Student Services
        public DbSet<StudentService> StudentServices { get; set; }
        public DbSet<ServiceSubscription> ServiceSubscriptions { get; set; }
        public DbSet<ServiceBillingRule> ServiceBillingRules { get; set; }
        
        // Staff
        public DbSet<FeeManagerDomain.Staff.Staff> Staff { get; set; } = null!;

        // Messaging
        public DbSet<IncomingSmsMessage> IncomingSmsMessages { get; set; }
        public DbSet<OutgoingSmsMessage> OutgoingSmsMessages { get; set; }
        public DbSet<MessageTemplate> MessageTemplates { get; set; }

        // Examinations
        public DbSet<Subject> Subjects { get; set; } = null!;
        public DbSet<GradeSubjectAssignment> GradeSubjectAssignments { get; set; } = null!;
        public DbSet<SubjectTeacherAssignment> SubjectTeacherAssignments { get; set; } = null!;
        public DbSet<GradeScale> GradeScales { get; set; } = null!;
        public DbSet<TermScoreSheet> TermScoreSheets { get; set; } = null!;
        public DbSet<StudentTermReport> StudentTermReports { get; set; } = null!;
        public DbSet<AttendanceSession> AttendanceSessions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure PostgreSQL-specific settings
            ConfigurePostgreSqlSettings(modelBuilder);

            // Configure Tenant entity
            ConfigureTenantEntity(modelBuilder);
            
            // Configure Identity entities
            ConfigureIdentityEntities(modelBuilder);
            
            // Apply tenant query filters
            ApplyTenantQueryFilters(modelBuilder);

            // Configure Staff entities
            ConfigureStaffEntities(modelBuilder);
            // Configure Level entity
            modelBuilder.Entity<Level>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new LevelId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.LevelName).IsRequired();
            });

            // Configure Grade entity
            modelBuilder.Entity<Grade>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new GradeId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.GradeName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.GradeNumber).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.MaxCapacity).IsRequired();
                entity.Property(e => e.CurrentEnrollment).IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();
                entity.Property(e => e.LevelId)
                    .HasConversion(id => id.Value, value => new LevelId(value));
                
                // Configure the relationship between Grade and Level
                entity.HasOne(g => g.Level)
                      .WithMany()
                      .HasForeignKey(g => g.LevelId)
                      .OnDelete(DeleteBehavior.Restrict);
                      
                // Create unique index for grade name within level (grades can have same number but not same name)
                entity.HasIndex(e => new { e.LevelId, e.GradeName })
                      .IsUnique()
                      .HasDatabaseName("IX_Grade_Level_GradeName");
            });

            // Configure Student entity
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new StudentId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.GradeId)
                    .HasConversion(id => id.Value, value => new GradeId(value));
                entity.Property(e => e.CompletedGradeId)
                    .HasConversion(id => id.HasValue ? (Guid?)id.Value.Value : null, value => value.HasValue ? new GradeId(value.Value) : (GradeId?)null);
                
                // Configure value objects
                entity.OwnsOne(e => e.StudentNumber, sn =>
                {
                    sn.Property(p => p.Value)
                      .HasColumnName("StudentNumber")
                      .IsRequired()
                      .HasMaxLength(20);
                    
                    // NOTE: uniqueness now enforced per-tenant below
                });
                
                entity.OwnsOne(e => e.AdmissionNumber, an =>
                {
                    an.Property(p => p.Value)
                      .HasColumnName("AdmissionNumber")
                      .IsRequired();
                    
                    // NOTE: uniqueness now enforced per-tenant below
                });
                
                entity.OwnsOne(e => e.Name, n =>
                {
                    n.Property(p => p.FirstName)
                     .HasColumnName("FirstName")
                     .IsRequired()
                     .HasMaxLength(100);
                    n.Property(p => p.LastName)
                     .HasColumnName("LastName")
                     .IsRequired()
                     .HasMaxLength(100);
                });
                
                // Configure basic properties
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.Sex).IsRequired().HasMaxLength(10);
                entity.Property(e => e.DateOfBirth).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.EnrollmentDate).IsRequired();
                
                // Configure inactive status properties
                entity.Property(e => e.InactiveReason).IsRequired();
                entity.Property(e => e.InactiveDate);
                entity.Property(e => e.InactiveNotes).HasMaxLength(500);
                
                // Configure contact information
                entity.Property(e => e.PhoneNumber).HasMaxLength(15);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.EmergencyContactName).HasMaxLength(100);
                entity.Property(e => e.EmergencyContactPhone).HasMaxLength(15);
                
                // Configure address information
                entity.Property(e => e.HomeAddress).HasMaxLength(200);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.State).HasMaxLength(100);
                entity.Property(e => e.PostalCode).HasMaxLength(20);
                
                // Configure guardian information
                entity.Property(e => e.GuardianName).HasMaxLength(100);
                entity.Property(e => e.GuardianRelationship).HasMaxLength(50);
                entity.Property(e => e.GuardianPhone).HasMaxLength(15);
                entity.Property(e => e.GuardianEmail).HasMaxLength(100);
                entity.Property(e => e.GuardianOccupation).HasMaxLength(100);
                entity.Property(e => e.GuardianWorkAddress).HasMaxLength(200);
                
                // Configure religious information
                entity.Property(e => e.Religion).HasMaxLength(50);
                entity.Property(e => e.Denomination).HasMaxLength(50);
                
                // Configure the relationship between Student and Grade
                entity.HasOne(s => s.Grade)
                      .WithMany()
                      .HasForeignKey(s => s.GradeId)
                      .OnDelete(DeleteBehavior.Restrict);

            // NOTE: Composite per-tenant unique indexes for StudentNumber & AdmissionNumber
            // are created via custom migration raw SQL to avoid EF owned property index limitation.
            });

            // Configure AcademicYear entity
            modelBuilder.Entity<AcademicYear>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new AcademicYearId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.YearName).IsRequired();
                entity.HasMany(e => e.Terms)
                      .WithOne(t => t.AcademicYear)
                      .HasForeignKey(t => t.AcademicYearId);
            });

            // Configure AcademicTerm entity
            modelBuilder.Entity<AcademicTerm>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new AcademicTermId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.AcademicYearId)
                    .HasConversion(id => id.Value, value => new AcademicYearId(value));
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.TermName).IsRequired();
            });

            // Configure BillItem entity
            modelBuilder.Entity<BillItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new BillItemId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.BillCode).IsRequired().HasMaxLength(20);
                entity.Property(e => e.BillName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.BillDescription).HasMaxLength(500);
                // Unique bill code per tenant
                entity.HasIndex(e => new { e.TenantId, e.BillCode }).IsUnique();
            });

            // Configure BillSchedule entity
            modelBuilder.Entity<BillSchedule>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new BillScheduleId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.BillItemId)
                    .HasConversion(id => id.Value, value => new BillItemId(value));
                entity.Property(e => e.GradeId)
                    .HasConversion(id => id.Value, value => new GradeId(value));
                entity.Property(e => e.AcademicTermId)
                    .HasConversion(id => id.Value, value => new AcademicTermId(value));
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.Amount).HasColumnType("numeric(18,2)");
                entity.Property(e => e.Description).HasMaxLength(500);
                
                // Configure relationship with BillItem
                entity.HasOne(bs => bs.BillItem)
                      .WithMany()
                      .HasForeignKey(bs => bs.BillItemId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Create unique index for GradeID, AcademicTermID, BillItemID combination
            entity.HasIndex(e => new { e.TenantId, e.GradeId, e.AcademicTermId, e.BillItemId })
                .IsUnique()
                .HasDatabaseName("IX_BillSchedule_Tenant_Grade_Term_BillItem");
            });

            // Configure StudentAccount entity
            modelBuilder.Entity<StudentAccount>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new StudentAccountId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.StudentId)
                    .HasConversion(id => id.Value, value => new StudentId(value));
                entity.Property(e => e.TenantId).IsRequired();
                
                // Configure value objects
                entity.OwnsOne(e => e.StudentNumber, sn =>
                {
                    sn.Property(p => p.Value)
                      .HasColumnName("StudentNumber")
                      .IsRequired()
                      .HasMaxLength(20);
                    
                    // NOTE: uniqueness now enforced per-tenant below on owning entity
                });
                
                entity.OwnsOne(e => e.Balance, b =>
                {
                    b.Property(p => p.Amount)
                     .HasColumnName("Balance")
                     .HasColumnType("numeric(18,2)")
                     .IsRequired();
                    b.Property(p => p.Currency)
                     .HasColumnName("BalanceCurrency")
                     .HasMaxLength(3)
                     .IsRequired();
                });
                
                // Configure other properties
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();
                
                // Configure relationship with Student
                entity.HasOne(sa => sa.Student)
                      .WithMany()
                      .HasForeignKey(sa => sa.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);

            // NOTE: Composite per-tenant unique index for StudentAccount.StudentNumber
            // is created via custom migration raw SQL.
            });

            // Configure BillPaymentLine entity
            modelBuilder.Entity<BillPaymentLine>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new BillPaymentLineId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.StudentAccountId)
                    .HasConversion(id => id.Value, value => new StudentAccountId(value));
                entity.Property(e => e.TermId)
                    .HasConversion(id => id.Value, value => new AcademicTermId(value));
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.TotalBill).HasColumnType("numeric(18,2)");
                entity.Property(e => e.TotalPaid).HasColumnType("numeric(18,2)");
                entity.Property(e => e.TotalRefunds).HasColumnType("numeric(18,2)");
                entity.Property(e => e.IsCurrent).IsRequired();
                
                // Configure relationship with StudentAccount
                entity.HasOne<StudentAccount>()
                      .WithMany()
                      .HasForeignKey(bpl => bpl.StudentAccountId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Configure relationship with AcademicTerm
                entity.HasOne<AcademicTerm>()
                      .WithMany()
                      .HasForeignKey(bpl => bpl.TermId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Create unique index for StudentAccountID and TermID combination
                entity.HasIndex(e => new { e.StudentAccountId, e.TermId })
                      .IsUnique()
                      .HasDatabaseName("IX_BillPaymentLine_Account_Term");
            });

            // Configure Bill entity
            modelBuilder.Entity<Bill>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new BillId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.BillPaymentLineId)
                    .HasConversion(id => id.Value, value => new BillPaymentLineId(value));
                entity.Property(e => e.AcademicTermId)
                    .HasConversion(id => id.Value, value => new AcademicTermId(value));
                entity.Property(e => e.OriginalAmount).HasColumnType("numeric(18,2)");
                entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
                
                // Cross-aggregate link to ServiceSubscription (no FK constraint — reference by identity only)
                entity.Property(e => e.ServiceSubscriptionId)
                      .HasColumnName("ServiceSubscriptionId")
                      .HasColumnType("uuid")
                      .IsRequired(false);
                entity.HasIndex(e => e.ServiceSubscriptionId)
                      .HasDatabaseName("IX_Bill_ServiceSubscriptionId");

                // Cross-aggregate link to BillSchedule (no FK constraint — reference by identity only)
                entity.Property(e => e.BillScheduleId)
                      .HasConversion(
                          id => id.HasValue ? id.Value.Value : (Guid?)null,
                          value => value.HasValue ? new BillScheduleId(value.Value) : (BillScheduleId?)null)
                      .HasColumnName("BillScheduleId")
                      .HasColumnType("uuid")
                      .IsRequired(false);
                entity.HasIndex(e => e.BillScheduleId)
                      .HasDatabaseName("IX_Bill_BillScheduleId");
                
                // Configure relationship with BillPaymentLine
                entity.HasOne(b => b.BillPaymentLine)
                      .WithMany(bpl => bpl.Bills)
                      .HasForeignKey(b => b.BillPaymentLineId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Configure relationship with AcademicTerm (shadow navigation)
                entity.HasOne<AcademicTerm>()
                      .WithMany()
                      .HasForeignKey(b => b.AcademicTermId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Payment entity
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new PaymentId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.BillPaymentLineId)
                    .HasConversion(id => id.Value, value => new BillPaymentLineId(value));
                entity.Property(e => e.Amount).HasColumnType("numeric(18,2)");
                entity.Property(e => e.PaymentMode).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Reference).IsRequired().HasMaxLength(100);
                
                // Configure relationship with BillPaymentLine
                entity.HasOne(p => p.BillPaymentLine)
                      .WithMany(bpl => bpl.Payments)
                      .HasForeignKey(p => p.BillPaymentLineId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Create unique index for Reference
                entity.HasIndex(e => e.Reference).IsUnique();
            });

            // Configure Refund entity
            modelBuilder.Entity<Refund>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new RefundId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.BillPaymentLineId)
                    .HasConversion(id => id.Value, value => new BillPaymentLineId(value));
                entity.Property(e => e.AcademicTermId)
                    .HasConversion(id => id.Value, value => new AcademicTermId(value));
                entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Amount).HasColumnType("numeric(18,2)");
                
                // Configure relationship with BillPaymentLine (shadow navigation)
                entity.HasOne<BillPaymentLine>()
                      .WithMany(bpl => bpl.Refunds)
                      .HasForeignKey(r => r.BillPaymentLineId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // Configure relationship with AcademicTerm (shadow navigation)
                entity.HasOne<AcademicTerm>()
                      .WithMany()
                      .HasForeignKey(r => r.AcademicTermId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure BalanceCarryForward entity
            modelBuilder.Entity<BalanceCarryForward>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new BalanceCarryForwardId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.BillPaymentLineId)
                    .HasConversion(id => id.Value, value => new BillPaymentLineId(value));
                entity.Property(e => e.TenantId).IsRequired();
                entity.OwnsOne(e => e.Amount, money =>
                {
                    money.Property(m => m.Amount).HasColumnName("Amount").HasColumnType("numeric(18,2)");
                    money.Property(m => m.Currency).HasColumnName("AmountCurrency");
                });
                entity.Property(e => e.Type).HasConversion<int>().IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();

                entity.HasOne<BillPaymentLine>()
                      .WithMany(bpl => bpl.CarryForwards)
                      .HasForeignKey(cf => cf.BillPaymentLineId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

                // Configure FeeWaiver entity
                modelBuilder.Entity<FeeWaiver>(entity =>
                {
                    entity.HasKey(e => e.Id);
                    entity.Property(e => e.Id)
                        .HasConversion(id => id.Value, value => new FeeWaiverId(value))
                        .ValueGeneratedNever();
                    entity.Property(e => e.BillId)
                        .HasConversion(id => id.Value, value => new BillId(value));
                    entity.Property(e => e.TenantId).IsRequired();
                    entity.Property(e => e.FixedAmount).HasColumnType("numeric(18,2)");
                    entity.Property(e => e.Percentage).HasColumnType("numeric(18,2)");
                    entity.Property(e => e.EffectiveWaiverAmount).HasColumnType("numeric(18,2)");
                    entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);
                    entity.Property(e => e.Type).HasConversion<int>();
                    entity.Property(e => e.Basis).HasConversion<int>();

                    // Per-bill relationship — FeeWaiver is a child of Bill
                    entity.HasOne<Bill>()
                        .WithMany(b => b.FeeWaivers)
                        .HasForeignKey(w => w.BillId)
                        .OnDelete(DeleteBehavior.Cascade);

                    entity.HasIndex(e => new { e.BillId, e.CreatedDate });
                });

            // Configure FinancialTransaction entity
            modelBuilder.Entity<FinancialTransaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new FinancialTransactionId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.StudentAccountId)
                    .HasConversion(id => id.Value, value => new StudentAccountId(value));
                entity.Property(e => e.GradeId)
                    .HasConversion(id => id.HasValue ? (Guid?)id.Value.Value : null, value => value.HasValue ? new GradeId(value.Value) : (GradeId?)null);
                entity.Property(e => e.AcademicTermId)
                    .HasConversion(id => id.Value, value => new AcademicTermId(value));
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.StudentName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.StudentNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
                entity.OwnsOne(e => e.Amount, a =>
                {
                    a.Property(p => p.Amount)
                     .HasColumnName("Amount")
                     .HasColumnType("numeric(18,2)")
                     .IsRequired();
                    a.Property(p => p.Currency)
                     .HasColumnName("AmountCurrency")
                     .HasMaxLength(3)
                     .IsRequired();
                });
                entity.Property(e => e.ReferenceNumber).HasMaxLength(200);
                entity.Property(e => e.Notes).HasMaxLength(1000);

                // Configure enum properties
                entity.Property(e => e.TransactionType).HasConversion<int>().IsRequired();
                entity.Property(e => e.PaymentMode).HasConversion<int?>();
                entity.Property(e => e.Status).HasConversion<int>();

                // Configure relationship with Grade (optional)
                entity.HasOne<Grade>()
                      .WithMany()
                      .HasForeignKey(ft => ft.GradeId)
                      .OnDelete(DeleteBehavior.SetNull);

                // Configure relationship with AcademicTerm
                entity.HasOne<AcademicTerm>()
                      .WithMany()
                      .HasForeignKey(ft => ft.AcademicTermId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Indexes for query performance
                entity.HasIndex(e => e.StudentNumber);
                entity.HasIndex(e => e.AcademicTermId);
                entity.HasIndex(e => e.TransactionDate);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.TransactionType);
                entity.HasIndex(e => new { e.StudentNumber, e.AcademicTermId });
            });

            // Configure StudentService entity
            modelBuilder.Entity<StudentService>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new StudentServiceId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.BasePrice).HasColumnType("numeric(18,2)");
                entity.Property(e => e.Category).IsRequired();
                entity.Property(e => e.BillingFrequency).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();
            });

            // Configure ServiceBillingRule entity
            modelBuilder.Entity<ServiceBillingRule>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new ServiceBillingRuleId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.StudentServiceId)
                    .HasConversion(id => id.Value, value => new StudentServiceId(value));
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.RuleName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.RuleDescription).HasMaxLength(500);
                entity.Property(e => e.FixedPrice).HasColumnType("numeric(18,2)");
                entity.Property(e => e.DiscountPercentage).HasColumnType("numeric(18,4)");
                entity.Property(e => e.DiscountAmount).HasColumnType("numeric(18,2)");
                entity.Property(e => e.ConditionKey).HasMaxLength(100);
                entity.Property(e => e.RuleType).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();

                entity.HasOne<StudentService>()
                      .WithMany(ss => ss.BillingRules)
                      .HasForeignKey(r => r.StudentServiceId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure ServiceSubscription entity
            modelBuilder.Entity<ServiceSubscription>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new ServiceSubscriptionId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.StudentId)
                    .HasConversion(id => id.Value, value => new StudentId(value));
                entity.Property(e => e.StudentServiceId)
                    .HasConversion(id => id.Value, value => new StudentServiceId(value));
                entity.Property(e => e.AcademicTermId)
                    .HasConversion(id => id.Value, value => new AcademicTermId(value));
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.CustomPrice).HasColumnType("numeric(18,2)");
                entity.Property(e => e.ConditionKey).HasMaxLength(100);
                entity.Property(e => e.SubscriptionLabel).HasMaxLength(200);
                entity.Property(e => e.SuspensionReason).HasMaxLength(500);
                entity.Property(e => e.SubscribedBy).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Status).IsRequired();

                entity.HasOne(s => s.Student)
                      .WithMany(st => st.ServiceSubscriptions)
                      .HasForeignKey(s => s.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.StudentService)
                      .WithMany()
                      .HasForeignKey(s => s.StudentServiceId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.AcademicTerm)
                      .WithMany()
                      .HasForeignKey(s => s.AcademicTermId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.StudentId, e.StudentServiceId, e.AcademicTermId, e.Status });
            });

            // ----------------------------------------------------------------
            // Examinations module
            // ----------------------------------------------------------------
            ConfigureExaminationEntities(modelBuilder);
        }

        private void ConfigureExaminationEntities(ModelBuilder modelBuilder)
        {
            // Subject aggregate root
            modelBuilder.Entity<Subject>(entity =>
            {
                entity.ToTable("Subjects");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new SubjectId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(20);
                entity.Property(e => e.LevelGroup).HasConversion<int>().IsRequired();
                entity.Property(e => e.IsCore).IsRequired();
                entity.Property(e => e.SortOrder).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();

                // Owned SubjectExamConfig (stored as columns on Subjects table)
                entity.OwnsOne(e => e.ExamConfig, cfg =>
                {
                    cfg.Property(p => p.ClassScoreMaxMark)
                       .HasColumnName("ClassScoreMaxMark")
                       .HasColumnType("numeric(6,2)")
                       .IsRequired();
                    cfg.Property(p => p.ExamScoreMaxMark)
                       .HasColumnName("ExamScoreMaxMark")
                       .HasColumnType("numeric(6,2)")
                       .IsRequired();
                    cfg.Property(p => p.HasComponents)
                       .HasColumnName("HasComponents")
                       .IsRequired();
                });

                // Owned collection ClassScoreComponentDef
                entity.OwnsMany(e => e.ComponentDefs, comp =>
                {
                    comp.ToTable("SubjectComponentDefs");
                    comp.WithOwner().HasForeignKey(c => c.SubjectId);
                    comp.HasKey(c => c.Id);
                    comp.Property(c => c.Id).ValueGeneratedNever();
                    comp.Property(c => c.SubjectId)
                        .HasConversion(id => id.Value, value => new SubjectId(value))
                        .IsRequired();
                    comp.Property(c => c.Name).IsRequired().HasMaxLength(100);
                    comp.Property(c => c.MaxMark).HasColumnType("numeric(6,2)").IsRequired();
                    comp.Property(c => c.SortOrder).IsRequired();
                });

                // Unique subject code per tenant per level group
                entity.HasIndex(e => new { e.TenantId, e.LevelGroup, e.Code })
                      .IsUnique()
                      .HasDatabaseName("IX_Subject_Tenant_LevelGroup_Code");

                entity.HasQueryFilter(s => s.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));
            });

            // GradeSubjectAssignment entity
            modelBuilder.Entity<GradeSubjectAssignment>(entity =>
            {
                entity.ToTable("GradeSubjectAssignments");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.GradeId).IsRequired();
                entity.Property(e => e.SubjectId).IsRequired();
                entity.Property(e => e.AssignedDate).IsRequired();

                // One assignment per grade-subject pair
                entity.HasIndex(e => new { e.GradeId, e.SubjectId })
                      .IsUnique()
                      .HasDatabaseName("IX_GradeSubjectAssignment_Grade_Subject");

                entity.HasQueryFilter(e => e.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));
            });

            // SubjectTeacherAssignment entity
            modelBuilder.Entity<SubjectTeacherAssignment>(entity =>
            {
                entity.ToTable("SubjectTeacherAssignments");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.StaffId).IsRequired();
                entity.Property(e => e.GradeId).IsRequired();
                entity.Property(e => e.SubjectId).IsRequired();
                entity.Property(e => e.TermId).IsRequired();
                entity.Property(e => e.AssignedDate).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();

                // One active assignment per staff-grade-subject-term
                entity.HasIndex(e => new { e.StaffId, e.GradeId, e.SubjectId, e.TermId })
                      .HasDatabaseName("IX_SubjectTeacherAssignment_Staff_Grade_Subject_Term");

                entity.HasQueryFilter(e => e.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));
            });

            // GradeScale aggregate root
            modelBuilder.Entity<GradeScale>(entity =>
            {
                entity.ToTable("GradeScales");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new GradeScaleId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.LevelGroup).HasConversion<int>().IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();

                // Owned collection of GradeScaleBand
                entity.OwnsMany(e => e.Bands, band =>
                {
                    band.ToTable("GradeScaleBands");
                    band.WithOwner().HasForeignKey(b => b.GradeScaleId);
                    band.HasKey(b => b.Id);
                    band.Property(b => b.Id).ValueGeneratedNever();
                    band.Property(b => b.GradeScaleId)
                        .HasConversion(id => id.Value, value => new GradeScaleId(value))
                        .IsRequired();
                    band.Property(b => b.LowerBound).HasColumnType("numeric(6,2)").IsRequired();
                    band.Property(b => b.UpperBound).HasColumnType("numeric(6,2)").IsRequired();
                    band.Property(b => b.GradeLetter).IsRequired().HasMaxLength(10);
                    band.Property(b => b.Remarks).HasMaxLength(100);
                    band.Property(b => b.SortOrder).IsRequired();
                });

                // One scale per tenant per level group
                entity.HasIndex(e => new { e.TenantId, e.LevelGroup })
                      .IsUnique()
                      .HasDatabaseName("IX_GradeScale_Tenant_LevelGroup");

                entity.HasQueryFilter(e => e.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));
            });

            // TermScoreSheet aggregate root
            modelBuilder.Entity<TermScoreSheet>(entity =>
            {
                entity.ToTable("TermScoreSheets");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new TermScoreSheetId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.TermId).IsRequired();
                entity.Property(e => e.GradeId).IsRequired();
                entity.Property(e => e.SubjectId).IsRequired();
                entity.Property(e => e.Status).HasConversion<int>().IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();

                // StudentSubjectScore children
                entity.OwnsMany(e => e.Scores, score =>
                {
                    score.ToTable("StudentSubjectScores");
                    score.WithOwner().HasForeignKey(s => s.TermScoreSheetId);
                    score.HasKey(s => s.Id);
                    score.Property(s => s.Id).ValueGeneratedNever();
                    score.Property(s => s.TermScoreSheetId)
                         .HasConversion(id => id.Value, value => new TermScoreSheetId(value))
                         .IsRequired();
                    score.Property(s => s.StudentId).IsRequired();
                    score.Property(s => s.ClassScore).HasColumnType("numeric(8,2)");
                    score.Property(s => s.ExamScore).HasColumnType("numeric(8,2)");
                    score.Property(s => s.GradeLetter).HasMaxLength(10);

                    score.HasIndex(s => new { s.StudentId })
                         .HasDatabaseName("IX_StudentSubjectScore_Student");

                    // ClassScoreComponentEntry children (grandchildren of TermScoreSheet)
                    score.OwnsMany(s => s.ComponentEntries, comp =>
                    {
                        comp.ToTable("ClassScoreComponentEntries");
                        comp.WithOwner().HasForeignKey("StudentSubjectScoreId");
                        comp.HasKey(c => c.Id);
                        comp.Property(c => c.Id).ValueGeneratedNever();
                        comp.Property(c => c.StudentSubjectScoreId).IsRequired();
                        comp.Property(c => c.ComponentDefinitionId).IsRequired();
                        comp.Property(c => c.RawScore).HasColumnType("numeric(8,2)").IsRequired();

                        comp.HasIndex(c => new { c.ComponentDefinitionId })
                            .HasDatabaseName("IX_ClassScoreComponentEntry_ComponentDef");
                    });
                });

                // One sheet per grade-subject-term
                entity.HasIndex(e => new { e.TenantId, e.GradeId, e.SubjectId, e.TermId })
                      .IsUnique()
                      .HasDatabaseName("IX_TermScoreSheet_Tenant_Grade_Subject_Term");

                entity.HasQueryFilter(e => e.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));
            });

            // StudentTermReport aggregate root
            modelBuilder.Entity<StudentTermReport>(entity =>
            {
                entity.ToTable("StudentTermReports");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new StudentTermReportId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.StudentId).IsRequired();
                entity.Property(e => e.TermId).IsRequired();
                entity.Property(e => e.GradeId).IsRequired();
                entity.Property(e => e.StudentName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.StudentNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.GradeName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TermName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AcademicYearName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.TotalAggregate).HasColumnType("numeric(10,2)");
                entity.Property(e => e.AverageScore).HasColumnType("numeric(6,2)");
                entity.Property(e => e.ConductRemark).HasMaxLength(2000);
                entity.Property(e => e.TeacherRemark).HasMaxLength(2000);
                entity.Property(e => e.HeadTeacherRemark).HasMaxLength(2000);
                entity.Property(e => e.PromotionStatus).HasConversion<int?>();
                entity.Property(e => e.IsGenerated).IsRequired();
                entity.Property(e => e.IsFinalized).IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();

                // SubjectReportLine children
                entity.OwnsMany(e => e.SubjectLines, line =>
                {
                    line.ToTable("SubjectReportLines");
                    line.WithOwner().HasForeignKey(l => l.StudentTermReportId);
                    line.HasKey(l => l.Id);
                    line.Property(l => l.Id).ValueGeneratedNever();
                    line.Property(l => l.StudentTermReportId)
                        .HasConversion(id => id.Value, value => new StudentTermReportId(value))
                        .IsRequired();
                    line.Property(l => l.SubjectId).IsRequired();
                    line.Property(l => l.SubjectName).IsRequired().HasMaxLength(150);
                    line.Property(l => l.SubjectCode).IsRequired().HasMaxLength(20);
                    line.Property(l => l.ClassScore).HasColumnType("numeric(8,2)");
                    line.Property(l => l.ExamScore).HasColumnType("numeric(8,2)");
                    line.Property(l => l.Total).HasColumnType("numeric(8,2)");
                    line.Property(l => l.GradeLetter).HasMaxLength(10);
                    line.Property(l => l.GradeRemarks).HasMaxLength(100);
                });

                // One report per student per term
                entity.HasIndex(e => new { e.TenantId, e.StudentId, e.TermId })
                      .IsUnique()
                      .HasDatabaseName("IX_StudentTermReport_Tenant_Student_Term");

                // Fast lookup of all reports for a class+term
                entity.HasIndex(e => new { e.TenantId, e.GradeId, e.TermId })
                      .HasDatabaseName("IX_StudentTermReport_Tenant_Grade_Term");

                entity.HasQueryFilter(e => e.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));
            });

            // AttendanceSession aggregate root
            modelBuilder.Entity<AttendanceSession>(entity =>
            {
                entity.ToTable("AttendanceSessions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new AttendanceSessionId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.GradeId).IsRequired();
                entity.Property(e => e.TermId).IsRequired();
                entity.Property(e => e.SessionDate).IsRequired();
                entity.Property(e => e.RecordedByStaffId).IsRequired();
                entity.Property(e => e.RecordedDate).IsRequired();

                // StudentAttendanceEntry children
                entity.OwnsMany(e => e.Entries, entry =>
                {
                    entry.ToTable("StudentAttendanceEntries");
                    entry.WithOwner().HasForeignKey(e => e.AttendanceSessionId);
                    entry.HasKey(e => e.Id);
                    entry.Property(e => e.Id).ValueGeneratedNever();
                    entry.Property(e => e.AttendanceSessionId)
                         .HasConversion(id => id.Value, value => new AttendanceSessionId(value))
                         .IsRequired();
                    entry.Property(e => e.StudentId).IsRequired();
                    entry.Property(e => e.Status).HasConversion<int>().IsRequired();

                    // One entry per student per session
                    entry.HasIndex(e => new { e.StudentId })
                         .HasDatabaseName("IX_StudentAttendanceEntry_Student");
                });

                // One session per grade per date
                entity.HasIndex(e => new { e.TenantId, e.GradeId, e.SessionDate })
                      .IsUnique()
                      .HasDatabaseName("IX_AttendanceSession_Tenant_Grade_Date");

                entity.HasIndex(e => new { e.TenantId, e.GradeId, e.TermId })
                      .HasDatabaseName("IX_AttendanceSession_Tenant_Grade_Term");

                entity.HasQueryFilter(e => e.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));
            });
        }

        private void ConfigureIdentityEntities(ModelBuilder modelBuilder)        {
            // Configure ApplicationUser
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.EmployeeNumber).HasMaxLength(20);
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("now() AT TIME ZONE 'UTC'");
            });

            // Configure ApplicationRole
            modelBuilder.Entity<ApplicationRole>(entity =>
            {
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("now() AT TIME ZONE 'UTC'");
            });

            // Configure ApplicationUserRole relationships
            modelBuilder.Entity<ApplicationUserRole>(entity =>
            {
                entity.HasKey(ur => new { ur.UserId, ur.RoleId });

                entity.HasOne(ur => ur.User)
                      .WithMany(u => u.UserRoles)
                      .HasForeignKey(ur => ur.UserId);

                entity.HasOne(ur => ur.Role)
                      .WithMany(r => r.UserRoles)
                      .HasForeignKey(ur => ur.RoleId);
            });

            // Configure Identity table names
            modelBuilder.Entity<ApplicationUser>().ToTable("Users");
            modelBuilder.Entity<ApplicationRole>().ToTable("Roles");
            modelBuilder.Entity<ApplicationUserRole>().ToTable("UserRoles");
            modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");
            modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("UserLogins");
            modelBuilder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");
            modelBuilder.Entity<IdentityUserToken<int>>().ToTable("UserTokens");
        }

        private void ConfigureTenantEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.DatabaseName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ContactEmail).IsRequired().HasMaxLength(255);
                entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
                entity.Property(e => e.CreatedDate).IsRequired().HasDefaultValueSql("now() AT TIME ZONE 'UTC'");
                entity.Property(e => e.SubscriptionType).IsRequired();
                entity.Property(e => e.TimeZone).HasMaxLength(50);
                entity.Property(e => e.Currency).HasMaxLength(10);
                entity.Property(e => e.LogoUrl).HasMaxLength(500);
                entity.Property(e => e.ThemeSettings).HasMaxLength(2000);

                // Create unique indexes
                entity.HasIndex(e => e.DatabaseName).IsUnique()
                      .HasDatabaseName("IX_Tenant_DatabaseName");
                entity.HasIndex(e => e.ContactEmail).IsUnique()
                      .HasDatabaseName("IX_Tenant_ContactEmail");
            });

            // Configure tenant relationships
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.HasOne(u => u.Tenant)
                      .WithMany()
                      .HasForeignKey(u => u.TenantId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired(false); // Make TenantId optional for SuperAdmin users
            });
        }

        private void ApplyTenantQueryFilters(ModelBuilder modelBuilder)
        {
            // Student filter
            modelBuilder.Entity<Student>()
                .HasQueryFilter(s => s.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // Grade filter
            modelBuilder.Entity<Grade>()
                .HasQueryFilter(g => g.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // Level filter
            modelBuilder.Entity<Level>()
                .HasQueryFilter(l => l.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // Academic Year filter
            modelBuilder.Entity<AcademicYear>()
                .HasQueryFilter(ay => ay.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // Academic Term filter
            modelBuilder.Entity<AcademicTerm>()
                .HasQueryFilter(at => at.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // BillPaymentLine filter
            modelBuilder.Entity<BillPaymentLine>()
                .HasQueryFilter(bpl => bpl.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // StudentAccount filter
            modelBuilder.Entity<StudentAccount>()
                .HasQueryFilter(sa => sa.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // StudentService filter
            modelBuilder.Entity<StudentService>()
                .HasQueryFilter(ss => ss.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // ServiceSubscription filter
            modelBuilder.Entity<ServiceSubscription>()
                .HasQueryFilter(sss => sss.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // BillItem filter
            modelBuilder.Entity<BillItem>()
                .HasQueryFilter(bi => bi.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // BillSchedule filter
            modelBuilder.Entity<BillSchedule>()
                .HasQueryFilter(bs => bs.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // FinancialTransaction filter
            modelBuilder.Entity<FinancialTransaction>()
                .HasQueryFilter(ft => ft.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // FeeWaiver filter
            modelBuilder.Entity<FeeWaiver>()
                .HasQueryFilter(w => w.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // Staff filter
            modelBuilder.Entity<FeeManagerDomain.Staff.Staff>()
                .HasQueryFilter(s => s.TenantId == (_tenantContext != null ? _tenantContext.CurrentTenantId : null));

            // ApplicationUser filter
            // Tenant-scoped requests should only see users in that tenant.
            // Non-tenant requests (for example, non-impersonating SuperAdmin) should only see global users.
            modelBuilder.Entity<ApplicationUser>()
                .HasQueryFilter(u =>
                    (_tenantContext != null && _tenantContext.CurrentTenantId.HasValue && u.TenantId == _tenantContext.CurrentTenantId) ||
                    (_tenantContext != null && !_tenantContext.CurrentTenantId.HasValue && u.TenantId == null));
        }

        private void ConfigureStaffEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FeeManagerDomain.Staff.Staff>(entity =>
            {
                entity.ToTable("Staff");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasConversion(id => id.Value, value => new StaffId(value))
                    .ValueGeneratedNever();
                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.Sex).IsRequired().HasMaxLength(10);
                entity.Property(e => e.StaffType).IsRequired();
                entity.Property(e => e.EmploymentType).IsRequired();
                entity.Property(e => e.DateOfEmployment).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.PhoneNumber).HasMaxLength(15);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.NationalIdNumber).HasMaxLength(50);
                entity.Property(e => e.StreetAddress).HasMaxLength(200);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.State).HasMaxLength(100);
                entity.Property(e => e.PostalCode).HasMaxLength(20);
                entity.Property(e => e.Department).HasMaxLength(100);
                entity.Property(e => e.Qualification).HasMaxLength(200);
                entity.Property(e => e.InactiveNotes).HasMaxLength(500);

                entity.OwnsOne(e => e.StaffNumber, sn =>
                {
                    sn.Property(p => p.Value)
                      .HasColumnName("StaffNumber")
                      .IsRequired()
                      .HasMaxLength(6);
                });

                entity.OwnsOne(e => e.Name, n =>
                {
                    n.Property(p => p.FirstName)
                     .HasColumnName("FirstName")
                     .IsRequired()
                     .HasMaxLength(100);
                    n.Property(p => p.LastName)
                     .HasColumnName("LastName")
                     .IsRequired()
                     .HasMaxLength(100);
                });

                // Optional FK to ApplicationUser
                entity.Property(e => e.UserId).IsRequired(false);
                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);

                // NOTE: Per-tenant unique index on StaffNumber is added via raw SQL in migration
                // to avoid EF Core owned property index limitation.
            });

            modelBuilder.Entity<GradeAssignment>(entity =>
            {
                entity.ToTable("StaffGradeAssignments");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.StaffId)
                    .HasConversion(id => id.Value, value => new StaffId(value))
                    .IsRequired();
                entity.Property(e => e.GradeId).IsRequired();
                entity.Property(e => e.IsClassTeacher).IsRequired();
                entity.Property(e => e.AssignedDate).IsRequired();
                entity.Property(e => e.TenantId).IsRequired();

                // One assignment per staff-grade pair
                entity.HasIndex(e => new { e.StaffId, e.GradeId })
                      .IsUnique()
                      .HasDatabaseName("IX_StaffGradeAssignment_Staff_Grade");

                // Fast lookup of class teacher per grade
                entity.HasIndex(e => new { e.GradeId, e.IsClassTeacher })
                      .HasDatabaseName("IX_StaffGradeAssignment_Grade_ClassTeacher");

                entity.HasOne<FeeManagerDomain.Staff.Staff>()
                      .WithMany(s => s.GradeAssignments)
                      .HasForeignKey(a => a.StaffId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigurePostgreSqlSettings(ModelBuilder modelBuilder)
        {
            // Configure PostgreSQL DateTime handling - use timestamp with time zone
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    {
                        // Use timestamp with time zone for PostgreSQL (this handles UTC automatically)
                        property.SetColumnType("timestamp with time zone");
                    }
                    
                    // Configure string properties for PostgreSQL
                    if (property.ClrType == typeof(string))
                    {
                        // Set default collation for text searches if not already set
                        if (property.GetCollation() == null)
                        {
                            property.SetCollation("default");
                        }
                    }
                }
            }
            
            // Configure PostgreSQL-specific features
            // Use PostgreSQL's default collation for text fields (case-sensitive by default)
            // For case-insensitive searches, we'll use ILIKE or LOWER() in queries instead
            // This is more PostgreSQL-native than trying to set collations
        }
    }
}
