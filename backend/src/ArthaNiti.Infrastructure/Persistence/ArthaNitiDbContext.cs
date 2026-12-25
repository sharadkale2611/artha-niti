
using ArthaNiti.Domain.Entites;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Persistence;

public class ArthaNitiDbContext : IdentityDbContext<AppUser, AppRole, string>
{
    public ArthaNitiDbContext(
        DbContextOptions<ArthaNitiDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantRole> TenantRoles { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppRole>().ToTable("AspNetRoles");

        builder.Entity<Tenant>()
            .HasQueryFilter(t => t.IsDeleted == false);

        builder.Entity<DocumentRequest>()
            .Property(x => x.ClientId)
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Entity<DocumentChecklistItem>()
            .Property(x => x.DocumentId)
            .IsRequired(false);

        builder.Entity<DocumentMovement>()
            .Property(x => x.DocumentId)
            .IsRequired(false);

        builder.Entity<StaffAttendance>(entity =>
        {
            entity.HasIndex(x => new { x.StaffId, x.AttendanceDate })
                .IsUnique()
                .HasDatabaseName("UQ_StaffAttendance_StaffDate");
            entity.Property(x => x.WorkingHours)
                .HasPrecision(9, 2)
                .HasComputedColumnSql(
                    "CASE WHEN [CheckOutTime] IS NULL THEN NULL ELSE CAST(ROUND(DATEDIFF(SECOND, [CheckInTime], [CheckOutTime]) / 3600.0, 2) AS DECIMAL(9,2)) END",
                    stored: true);
        });

    }

    //public DbSet<Tenant> Tenants { get; set; } = null!;
    public DbSet<TenantUserRole> TenantUserRoles { get; set; }
    public DbSet<TenantUser> TenantUsers { get; set; }
    public DbSet<TenantSetting> TenantSettings { get; set; }

    public DbSet<TenantRolePermission> TenantRolePermissions { get; set; }
    public DbSet<Menu> Menus { get; set; }
    public DbSet<TenantAuditLog> TenantAuditLogs { get; set; }
    public DbSet<TenantDomain> TenantDomains { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<MenuPermission> MenuPermissions { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
    public DbSet<TenantModule> TenantModules { get; set; }
    public DbSet<SubscriptionFeature> SubscriptionFeatures { get; set; }
    public DbSet<SubscriptionPlanPrice> SubscriptionPlanPrices { get; set; }

    public DbSet<TenantContact> TenantContacts { get; set; }

    public DbSet<TenantSubscription> TenantSubscriptions { get; set; }
    public DbSet<SubscriptionPlanFeature> SubscriptionPlanFeatures { get; set; }
    public DbSet<ModulePermissionMatrix> ModulePermissionMatrixs { get; set; }
    public DbSet<TenantInvoice> TenantInvoices { get; set; }
    public DbSet<TenantInvoiceItem> TenantInvoiceItems { get; set; }
    public DbSet<TenantPayment> TenantPayments { get; set; }
    public DbSet<TenantPaymentAttempt> TenantPaymentAttempts { get; set; }

    public DbSet<PlanModuleMapping> PlanModuleMappings { get; set; }

    public DbSet<State> States { get; set; }

    public DbSet<City> Cities { get; set; }
    public DbSet<DocumentFolder> DocumentFolders { get; set; }
    public DbSet<Document> Documents { get; set; }


    public DbSet<TenantUser_Roles> TenantUser_Roles { get; set; }
    public DbSet<DocumentChecklist> DocumentChecklists { get; set; }
    public DbSet<DocumentChecklistItem> DocumentChecklistItems { get; set; }
    public DbSet<Staff> Staff { get; set; }
    public DbSet<StaffAttendance> StaffAttendances { get; set; }
    public DbSet<DocumentRequest> DocumentRequests { get; set; }
    public DbSet<DocumentMovement> DocumentMovements { get; set; }

    public DbSet<Client> Clients { get; set; }

    public DbSet<ClientGroup> ClientGroups { get; set; }

    public DbSet<ClientOnboarding> ClientOnboardings { get; set; }

    public DbSet<ClientOnboardingStep> ClientOnboardingSteps { get; set; }

    public DbSet<OnboardingStage> OnboardingStages { get; set; }
    public DbSet<TaxRate> TaxRates { get; set; }

    //public DbSet<TaxGroupDetail> TaxGroupDetails { get; set; }

    public DbSet<ClientGSTRegistration> ClientGSTRegistrations { get; set; }

   // public DbSet<TaxRate> TaxRates { get; set; }
    //public DbSet<TaxGroup> TaxGroups { get; set; }
    public DbSet<TaxGroupDetail> TaxGroupDetails { get; set; }
    public DbSet<GSTImportLine> GSTImportLines { get; set; }

    public DbSet<TaxGroup> TaxGroups {  get; set; }

    public DbSet<FinancialYear> FinancialYears { get; set; }

    public DbSet<DocumentType> DocumentTypes { get; set; }

    public DbSet<ClientGSTLocation> ClientGSTLocations { get; set; }
    public DbSet<GSTImport> GSTImports { get; set; }


    public DbSet<GSTTransaction> GSTTransactions { get; set; }

    public DbSet<GSTTransactionItem> GSTTransactionItems { get; set; }
    public DbSet<GSTReturn> GSTReturns { get; set; }

    public DbSet<GSTReturnValidation> GSTReturnValidations { get; set; }
    // DbSet-End
}

