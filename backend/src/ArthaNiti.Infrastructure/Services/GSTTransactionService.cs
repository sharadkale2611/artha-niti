
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.DTOs.GSTTransactions;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace ArthaNiti.Infrastructure.Services
{
    public class GSTTransactionService : IGSTTransactionService
    {
        private readonly ArthaNitiDbContext _context;

        public GSTTransactionService(ArthaNitiDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<List<GSTTransactionResponseDto>> GetAllAsync(
            int tenantId)
        {
            var transactions = await _context.GSTTransactions
                .AsNoTracking()
                .Where(x => x.TenantId == tenantId && !x.IsDeleted)
                .OrderByDescending(x => x.TransactionDate)
                .ThenByDescending(x => x.GSTTransactionId)
                .ToListAsync();

            var items = await _context.GSTTransactionItems
                .AsNoTracking()
                .Where(x => x.TenantId == tenantId && !x.IsDeleted)
                .ToListAsync();

            var itemLookup = items.ToLookup(x => x.GSTTransactionId);

            return transactions.Select(x =>
                MapResponse(x, itemLookup[x.GSTTransactionId].ToList()))
                .ToList();
        }

        // GET BY ID
        public async Task<GSTTransactionResponseDto?> GetByIdAsync(
            int tenantId,
            int id)
        {
            var transaction = await _context.GSTTransactions
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.GSTTransactionId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (transaction == null)
                return null;

            var items = await _context.GSTTransactionItems
                .AsNoTracking()
                .Where(x =>
                    x.GSTTransactionId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .ToListAsync();

            return MapResponse(transaction, items);
        }

        // CREATE
        public async Task<GSTTransactionResponseDto> CreateAsync(
            int tenantId,
            GSTTransactionCreateDto dto,
            string userId)
        {
            ValidateRequest(dto);

            if (dto.TransactionStatus != "Draft" &&
                dto.TransactionStatus != "Pending" &&
                dto.TransactionStatus != "Completed")
            {
                throw new ArgumentException(
                    "Invalid status for a new transaction.");
            }

            bool isInterState = await ValidateMastersAsync(
                tenantId, dto);

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var entity = new GSTTransaction
                {
                    TenantId = tenantId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId,
                    IsDeleted = false
                };

                MapEntity(entity, dto);

                var items = CalculateItems(
                    tenantId,
                    dto.Items,
                    isInterState,
                    userId);

                CalculateTotals(entity, items);

                _context.GSTTransactions.Add(entity);
                await _context.SaveChangesAsync();

                foreach (var item in items)
                {
                    item.GSTTransactionId = entity.GSTTransactionId;
                }

                _context.GSTTransactionItems.AddRange(items);
                await _context.SaveChangesAsync();

                await dbTransaction.CommitAsync();

                return MapResponse(entity, items);
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // UPDATE
        public async Task<GSTTransactionResponseDto?> UpdateAsync(
            int tenantId,
            int id,
            GSTTransactionUpdateDto dto,
            string userId)
        {
            var entity = await _context.GSTTransactions
                .FirstOrDefaultAsync(x =>
                    x.GSTTransactionId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (entity == null)
                return null;

            if (entity.TransactionStatus == "Filed" ||
                entity.TransactionStatus == "Cancelled")
            {
                throw new InvalidOperationException(
                    "Filed or cancelled transactions cannot be updated.");
            }

            ValidateRequest(dto);

            if (dto.TransactionStatus == "Filed" ||
                dto.TransactionStatus == "Cancelled")
            {
                throw new InvalidOperationException(
                    "Use the appropriate status workflow.");
            }

            bool isInterState = await ValidateMastersAsync(
                tenantId, dto, id);

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                MapEntity(entity, dto);

                entity.UpdatedAt = DateTime.UtcNow;
                entity.UpdatedBy = userId;

                var existingItems = await _context.GSTTransactionItems
                    .Where(x =>
                        x.GSTTransactionId == id &&
                        x.TenantId == tenantId &&
                        !x.IsDeleted)
                    .ToListAsync();

                foreach (var item in existingItems)
                {
                    item.IsDeleted = true;
                    item.IsActive = false;
                    item.UpdatedAt = DateTime.UtcNow;
                    item.UpdatedBy = userId;
                }

                var newItems = CalculateItems(
                    tenantId,
                    dto.Items,
                    isInterState,
                    userId);

                foreach (var item in newItems)
                {
                    item.GSTTransactionId = id;
                }

                CalculateTotals(entity, newItems);

                _context.GSTTransactionItems.AddRange(newItems);
                await _context.SaveChangesAsync();

                await dbTransaction.CommitAsync();

                return MapResponse(entity, newItems);
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            int tenantId,
            int id,
            string userId)
        {
            var entity = await _context.GSTTransactions
                .FirstOrDefaultAsync(x =>
                    x.GSTTransactionId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (entity == null)
                return false;

            if (entity.TransactionStatus != "Draft")
            {
                throw new InvalidOperationException(
                    "Only draft transactions can be deleted.");
            }

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                entity.IsDeleted = true;
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;
                entity.UpdatedBy = userId;

                var items = await _context.GSTTransactionItems
                    .Where(x =>
                        x.GSTTransactionId == id &&
                        x.TenantId == tenantId &&
                        !x.IsDeleted)
                    .ToListAsync();

                foreach (var item in items)
                {
                    item.IsDeleted = true;
                    item.IsActive = false;
                    item.UpdatedAt = DateTime.UtcNow;
                    item.UpdatedBy = userId;
                }

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return true;
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // REQUEST VALIDATION
        private static void ValidateRequest(
            GSTTransactionCreateDto dto)
        {
            if (dto.ClientId <= 0)
                throw new ArgumentException("Invalid ClientId.");

            if (dto.GSTRegistrationId <= 0)
                throw new ArgumentException("Invalid GSTRegistrationId.");

            if (string.IsNullOrWhiteSpace(dto.TransactionNumber))
                throw new ArgumentException("Transaction number is required.");

            if (string.IsNullOrWhiteSpace(dto.TransactionType))
                throw new ArgumentException("Transaction type is required.");

            if (string.IsNullOrWhiteSpace(dto.PartyName))
                throw new ArgumentException("Party name is required.");

            if (!dto.TransactionDate.HasValue)
                throw new ArgumentException("Transaction date is required.");

            if (dto.DueDate.HasValue &&
                dto.DueDate.Value.Date < dto.TransactionDate.Value.Date)
            {
                throw new ArgumentException(
                    "Due date cannot be before transaction date.");
            }

            string[] transactionTypes =
            {
                "Sales", "Purchase", "CreditNote", "DebitNote"
            };

            if (!transactionTypes.Contains(dto.TransactionType))
                throw new ArgumentException("Invalid transaction type.");

            string[] statuses =
            {
                "Draft", "Pending", "Completed", "Filed", "Cancelled"
            };

            if (!statuses.Contains(dto.TransactionStatus))
                throw new ArgumentException("Invalid transaction status.");

            if (dto.Items == null)
                throw new ArgumentException("Items cannot be null.");

            if (dto.TransactionStatus != "Draft" && dto.Items.Count == 0)
            {
                throw new ArgumentException(
                    "At least one transaction item is required.");
            }

            bool isNote = dto.TransactionType == "CreditNote" ||
                          dto.TransactionType == "DebitNote";

            if (isNote)
            {
                if (!dto.OriginalTransactionId.HasValue ||
                    dto.OriginalTransactionId.Value <= 0)
                {
                    throw new ArgumentException(
                        "Original transaction is required.");
                }

                if (string.IsNullOrWhiteSpace(dto.Reason))
                    throw new ArgumentException("Reason is required.");
            }
            else if (dto.OriginalTransactionId.HasValue)
            {
                throw new ArgumentException(
                    "Sales and purchase invoices cannot reference an original transaction.");
            }

            foreach (var item in dto.Items)
            {
                if (string.IsNullOrWhiteSpace(item.ItemDescription))
                    throw new ArgumentException("Item description is required.");

                if (item.Quantity <= 0)
                    throw new ArgumentException(
                        "Quantity must be greater than zero.");

                if (item.Rate < 0 || item.DiscountAmount < 0)
                    throw new ArgumentException(
                        "Rate and discount cannot be negative.");

                if (item.DiscountAmount > item.Quantity * item.Rate)
                    throw new ArgumentException(
                        "Discount cannot exceed item amount.");

                if (item.GSTRate < 0 || item.GSTRate > 100 ||
                    item.CESSRate < 0 || item.CESSRate > 100)
                {
                    throw new ArgumentException("Invalid tax rate.");
                }

                if (decimal.Round(item.Quantity, 3) != item.Quantity ||
                    decimal.Round(item.Rate, 2) != item.Rate ||
                    decimal.Round(item.DiscountAmount, 2) != item.DiscountAmount ||
                    decimal.Round(item.GSTRate, 2) != item.GSTRate ||
                    decimal.Round(item.CESSRate, 2) != item.CESSRate)
                {
                    throw new ArgumentException(
                        "Invalid decimal precision.");
                }
            }
        }

        // MASTER VALIDATION
        private async Task<bool> ValidateMastersAsync(
            int tenantId,
            GSTTransactionCreateDto dto,
            int? transactionId = null)
        {
            var date = dto.TransactionDate!.Value.Date;

            // 1. Validate client
            var clientExists = await _context.Clients.AnyAsync(x =>
                x.Id == dto.ClientId &&
                x.TenantId == tenantId &&
                !x.IsDeleted &&
                x.Status == "Active");

            if (!clientExists)
                throw new ArgumentException("Invalid or inactive client.");

            // 2. Validate GST registration
            var registration = await _context.ClientGSTRegistrations
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.GSTRegistrationId == dto.GSTRegistrationId &&
                    x.ClientId == dto.ClientId &&
                    x.TenantId == tenantId &&
                    x.IsActive &&
                    !x.IsDeleted &&
                    x.Status == "Active");

            if (registration == null)
                throw new ArgumentException("Invalid GST registration.");

            if (registration.RegistrationDate.HasValue &&
                registration.RegistrationDate.Value.Date > date)
            {
                throw new ArgumentException(
                    "Transaction date is before GST registration date.");
            }

            // 3. Validate original transaction for notes
            GSTTransaction? originalTransaction = null;

            if (dto.TransactionType == "CreditNote" ||
                dto.TransactionType == "DebitNote")
            {
                int originalId = dto.OriginalTransactionId!.Value;

                originalTransaction = await _context.GSTTransactions
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.GSTTransactionId == originalId &&
                        x.TenantId == tenantId &&
                        !x.IsDeleted &&
                        x.IsActive);

                if (originalTransaction == null)
                    throw new ArgumentException(
                        "Original transaction was not found.");

                string expectedType =
                    dto.TransactionType == "CreditNote"
                        ? "Sales"
                        : "Purchase";

                if (originalTransaction.TransactionType != expectedType)
                {
                    throw new ArgumentException(
                        dto.TransactionType == "CreditNote"
                            ? "Credit Note must reference a Sales Invoice."
                            : "Debit Note must reference a Purchase Invoice.");
                }

                if (originalTransaction.TransactionStatus != "Completed" &&
                    originalTransaction.TransactionStatus != "Filed")
                {
                    throw new ArgumentException(
                        "Original invoice must be Completed or Filed.");
                }

                if (originalTransaction.ClientId != dto.ClientId ||
                    originalTransaction.GSTRegistrationId != dto.GSTRegistrationId)
                {
                    throw new ArgumentException(
                        "Original transaction must belong to the same client and GST registration.");
                }

                if (originalTransaction.GSTTransactionId == transactionId)
                {
                    throw new ArgumentException(
                        "A transaction cannot reference itself.");
                }

                // Use the original invoice's GST details for the note.
                dto.GSTLocationId = originalTransaction.GSTLocationId;
                dto.PlaceOfSupplyStateId =
                    originalTransaction.PlaceOfSupplyStateId;
                dto.SupplyType = originalTransaction.SupplyType;
                dto.ReverseCharge = originalTransaction.ReverseCharge;

                dto.PartyName = originalTransaction.PartyName;
                dto.PartyGSTIN = originalTransaction.PartyGSTIN;
                dto.PartyEmail = originalTransaction.PartyEmail;
                dto.PartyMobile = originalTransaction.PartyMobile;
                dto.BillingAddress = originalTransaction.BillingAddress;
                dto.ShippingAddress = originalTransaction.ShippingAddress;
            }

            // 4. Validate GST location
            if (dto.GSTLocationId.HasValue)
            {
                var location = await _context.ClientGSTLocations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.GSTLocationId == dto.GSTLocationId.Value &&
                        x.GSTRegistrationId == dto.GSTRegistrationId &&
                        x.ClientId == dto.ClientId &&
                        x.TenantId == tenantId &&
                        x.IsActive &&
                        !x.IsDeleted);

                if (location == null)
                    throw new ArgumentException("Invalid GST location.");

                if (location.StateId != registration.StateId)
                    throw new ArgumentException(
                        "GST location state does not match registration.");
            }

            // 5. Validate place of supply
            if (!dto.PlaceOfSupplyStateId.HasValue)
                throw new ArgumentException(
                    "Place of supply state is required.");

            var stateExists = await _context.States.AnyAsync(x =>
                x.StateId == dto.PlaceOfSupplyStateId.Value &&
                x.IsActive &&
                !x.IsDeleted);

            if (!stateExists)
                throw new ArgumentException("Invalid place of supply.");

            // Supported workflows
            if (dto.ReverseCharge ||
                registration.IsComposition ||
                (dto.SupplyType != "B2B" &&
                 dto.SupplyType != "B2C"))
            {
                throw new ArgumentException(
                    "This transaction requires a separate GST workflow.");
            }

            // 6. Resolve supplier state
            int supplierStateId = registration.StateId;

            var partyGSTIN = dto.PartyGSTIN?
                .Trim()
                .ToUpperInvariant();

            // Purchase and Debit Note use supplier GSTIN state.
            if (dto.TransactionType == "Purchase" ||
                dto.TransactionType == "DebitNote")
            {
                if (string.IsNullOrWhiteSpace(partyGSTIN) ||
                    !Regex.IsMatch(
                        partyGSTIN,
                        @"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$"))
                {
                    throw new ArgumentException(
                        "Valid supplier GSTIN is required for purchase invoices and debit notes.");
                }

                var gstCode = partyGSTIN.Substring(0, 2);

                var states = await _context.States
                    .AsNoTracking()
                    .Where(x => x.IsActive && !x.IsDeleted)
                    .ToListAsync();

                var supplierState = states.FirstOrDefault(x =>
                    Regex.Match(
                        (x.Code ?? "").Trim(),
                        @"\b\d{2}$").Value == gstCode);

                if (supplierState == null)
                    throw new ArgumentException(
                        "Supplier GSTIN state not found.");

                supplierStateId = supplierState.StateId;
            }

            bool isInterState =
                supplierStateId != dto.PlaceOfSupplyStateId.Value;

            // 7. Validate duplicate transaction number
            int financialYear = date.Month >= 4
                ? date.Year
                : date.Year - 1;

            var fyStart = new DateTime(financialYear, 4, 1);
            var fyEnd = fyStart.AddYears(1);

            var invoiceNumber = dto.TransactionNumber.Trim();

            var duplicateExists = await _context.GSTTransactions
                .AnyAsync(x =>
                    x.TenantId == tenantId &&
                    x.GSTRegistrationId == dto.GSTRegistrationId &&
                    x.TransactionType == dto.TransactionType &&
                    x.TransactionNumber == invoiceNumber &&
                    x.TransactionDate >= fyStart &&
                    x.TransactionDate < fyEnd &&
                    !x.IsDeleted &&
                    (dto.TransactionType == "Sales" ||
                     x.PartyGSTIN == partyGSTIN) &&
                    (!transactionId.HasValue ||
                     x.GSTTransactionId != transactionId.Value));

            if (duplicateExists)
                throw new InvalidOperationException(
                    "Transaction number already exists in this financial year.");

            // 8. Validate tax groups and mapped rates
            foreach (var item in dto.Items)
            {
                if (!item.TaxGroupId.HasValue)
                    throw new ArgumentException(
                        "Tax group is required for each item.");

                var taxGroup = await _context.TaxGroups
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.TaxGroupId == item.TaxGroupId.Value &&
                        x.TenantId == tenantId &&
                        x.IsActive &&
                        !x.IsDeleted &&
                        (!x.EffectiveFrom.HasValue ||
                         x.EffectiveFrom.Value.Date <= date) &&
                        (!x.EffectiveTo.HasValue ||
                         x.EffectiveTo.Value.Date >= date));

                if (taxGroup == null)
                    throw new ArgumentException(
                        "Invalid or expired tax group.");

                var rates = await (
                    from detail in _context.TaxGroupDetails.AsNoTracking()
                    join rate in _context.TaxRates.AsNoTracking()
                        on new { detail.TaxRateId, detail.TenantId }
                        equals new { rate.TaxRateId, rate.TenantId }
                    where detail.TenantId == tenantId
                        && detail.TaxGroupId == taxGroup.TaxGroupId
                        && detail.IsActive
                        && !detail.IsDeleted
                        && rate.IsActive
                        && !rate.IsDeleted
                        && rate.EffectiveFrom.Date <= date
                        && (!rate.EffectiveTo.HasValue ||
                            rate.EffectiveTo.Value.Date >= date)
                    orderby detail.Sequence
                    select rate
                ).ToListAsync();

                if (rates.Count == 0)
                    throw new ArgumentException(
                        "No effective tax rates mapped to this tax group.");

                if (rates.Any(x =>
                    x.TaxComponent != "CGST" &&
                    x.TaxComponent != "SGST" &&
                    x.TaxComponent != "IGST" &&
                    x.TaxComponent != "CESS"))
                {
                    throw new ArgumentException(
                        "Unsupported tax component.");
                }

                if (rates.GroupBy(x => x.TaxComponent)
                    .Any(x => x.Count() > 1))
                {
                    throw new ArgumentException(
                        "Duplicate tax components in tax group.");
                }

                if (rates.Any(x =>
                    x.Rate < 0 || Round(x.Rate) != x.Rate))
                {
                    throw new ArgumentException(
                        "Invalid mapped tax rate.");
                }

                decimal cgst = rates
                    .Where(x => x.TaxComponent == "CGST")
                    .Sum(x => x.Rate);

                decimal sgst = rates
                    .Where(x => x.TaxComponent == "SGST")
                    .Sum(x => x.Rate);

                decimal igst = rates
                    .Where(x => x.TaxComponent == "IGST")
                    .Sum(x => x.Rate);

                decimal cess = rates
                    .Where(x => x.TaxComponent == "CESS")
                    .Sum(x => x.Rate);

                // 9. Validate supply mode and tax components
                if (isInterState)
                {
                    if (!rates.Any(x => x.TaxComponent == "IGST") ||
                        rates.Any(x =>
                            x.TaxComponent == "CGST" ||
                            x.TaxComponent == "SGST"))
                    {
                        throw new ArgumentException(
                            "Select a valid Inter-State tax group.");
                    }
                }
                else
                {
                    if (!rates.Any(x => x.TaxComponent == "CGST") ||
                        !rates.Any(x => x.TaxComponent == "SGST") ||
                        rates.Any(x => x.TaxComponent == "IGST") ||
                        cgst != sgst)
                    {
                        throw new ArgumentException(
                            "Select a valid Intra-State tax group.");
                    }
                }

                decimal gstRate = isInterState
                    ? igst
                    : cgst + sgst;

                if (gstRate > 100)
                    throw new ArgumentException("Invalid mapped GST rate.");

                if (item.GSTRate != gstRate ||
                    item.CESSRate != cess)
                {
                    throw new ArgumentException(
                        "Tax rates do not match the selected tax group.");
                }

                // Use verified database rates.
                item.GSTRate = gstRate;
                item.CESSRate = cess;
            }

            return isInterState;
        }

        // MAP REQUEST TO ENTITY
        private static void MapEntity(
            GSTTransaction entity,
            GSTTransactionCreateDto dto)
        {
            entity.ClientId = dto.ClientId;
            entity.GSTRegistrationId = dto.GSTRegistrationId;
            entity.GSTLocationId = dto.GSTLocationId;

            entity.TransactionNumber = dto.TransactionNumber.Trim();
            entity.TransactionType = dto.TransactionType;
            entity.TransactionDate = dto.TransactionDate!.Value.Date;
            entity.DueDate = dto.DueDate?.Date;

            entity.PartyName = dto.PartyName.Trim();
            entity.PartyGSTIN = dto.PartyGSTIN?
                .Trim().ToUpperInvariant();

            entity.PartyEmail = dto.PartyEmail;
            entity.PartyMobile = dto.PartyMobile;
            entity.BillingAddress = dto.BillingAddress;
            entity.ShippingAddress = dto.ShippingAddress;

            entity.PlaceOfSupplyStateId = dto.PlaceOfSupplyStateId;
            entity.SupplyType = dto.SupplyType;
            entity.ReverseCharge = dto.ReverseCharge;

            entity.OriginalTransactionId = dto.OriginalTransactionId;
            entity.Reason = dto.Reason;

            entity.EWayBillNumber = dto.EWayBillNumber;
            entity.EInvoiceIRN = dto.EInvoiceIRN;

            entity.RoundOffAmount = Round(dto.RoundOffAmount);
            entity.ITCEligibility = dto.ITCEligibility;
            entity.PaymentStatus = dto.PaymentStatus;
            entity.TransactionStatus = dto.TransactionStatus;

            entity.Notes = dto.Notes;
            entity.IsActive = dto.IsActive;
        }

        // ITEM CALCULATION
        private static List<GSTTransactionItem> CalculateItems(
            int tenantId,
            List<GSTTransactionItemCreateDto> dtoItems,
            bool isInterState,
            string userId)
        {
            var items = new List<GSTTransactionItem>();

            foreach (var dto in dtoItems)
            {
                decimal taxableValue = Round(
                    (dto.Quantity * dto.Rate) - dto.DiscountAmount);

                decimal igstRate = isInterState ? dto.GSTRate : 0;
                decimal cgstRate = isInterState ? 0 : dto.GSTRate / 2;
                decimal sgstRate = isInterState ? 0 : dto.GSTRate / 2;

                if (Round(cgstRate) != cgstRate ||
                    Round(sgstRate) != sgstRate)
                {
                    throw new ArgumentException(
                        "GST rate split exceeds database precision.");
                }

                decimal igstAmount =
                    Round(taxableValue * igstRate / 100);

                decimal cgstAmount =
                    Round(taxableValue * cgstRate / 100);

                decimal sgstAmount =
                    Round(taxableValue * sgstRate / 100);

                decimal cessAmount =
                    Round(taxableValue * dto.CESSRate / 100);

                var item = new GSTTransactionItem
                {
                    TenantId = tenantId,
                    TaxGroupId = dto.TaxGroupId,

                    ItemDescription = dto.ItemDescription.Trim(),
                    HSN_SAC = dto.HSN_SAC,

                    Quantity = dto.Quantity,
                    Unit = dto.Unit,

                    Rate = dto.Rate,
                    DiscountAmount = dto.DiscountAmount,
                    TaxableValue = taxableValue,

                    GSTRate = dto.GSTRate,

                    IGSTRate = igstRate,
                    CGSTRate = cgstRate,
                    SGSTRate = sgstRate,
                    CESSRate = dto.CESSRate,

                    IGSTAmount = igstAmount,
                    CGSTAmount = cgstAmount,
                    SGSTAmount = sgstAmount,
                    CESSAmount = cessAmount,

                    TotalAmount = Round(
                        taxableValue +
                        igstAmount +
                        cgstAmount +
                        sgstAmount +
                        cessAmount),

                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                items.Add(item);
            }

            return items;
        }

        // HEADER TOTAL CALCULATION
        private static void CalculateTotals(
            GSTTransaction entity,
            List<GSTTransactionItem> items)
        {
            entity.TaxableAmount = items.Sum(x => x.TaxableValue);
            entity.IGSTAmount = items.Sum(x => x.IGSTAmount);
            entity.CGSTAmount = items.Sum(x => x.CGSTAmount);
            entity.SGSTAmount = items.Sum(x => x.SGSTAmount);
            entity.CESSAmount = items.Sum(x => x.CESSAmount);
            entity.DiscountAmount = items.Sum(x => x.DiscountAmount);

            entity.TotalAmount = Round(
                items.Sum(x => x.TotalAmount) +
                entity.RoundOffAmount);

            if (entity.TotalAmount < 0)
                throw new ArgumentException(
                    "Total amount cannot be negative.");
        }

        // MAP RESPONSE
        private static GSTTransactionResponseDto MapResponse(
            GSTTransaction entity,
            List<GSTTransactionItem> items)
        {
            return new GSTTransactionResponseDto
            {
                GSTTransactionId = entity.GSTTransactionId,

                TenantId = entity.TenantId,
                ClientId = entity.ClientId,
                GSTRegistrationId = entity.GSTRegistrationId,
                GSTLocationId = entity.GSTLocationId,

                TransactionNumber = entity.TransactionNumber,
                TransactionType = entity.TransactionType,

                TransactionDate = entity.TransactionDate,
                DueDate = entity.DueDate,

                PartyName = entity.PartyName,
                PartyGSTIN = entity.PartyGSTIN,
                PartyEmail = entity.PartyEmail,
                PartyMobile = entity.PartyMobile,

                BillingAddress = entity.BillingAddress,
                ShippingAddress = entity.ShippingAddress,

                PlaceOfSupplyStateId = entity.PlaceOfSupplyStateId,
                SupplyType = entity.SupplyType,
                ReverseCharge = entity.ReverseCharge,

                OriginalTransactionId = entity.OriginalTransactionId,
                Reason = entity.Reason,

                EWayBillNumber = entity.EWayBillNumber,
                EInvoiceIRN = entity.EInvoiceIRN,

                TaxableAmount = entity.TaxableAmount,
                IGSTAmount = entity.IGSTAmount,
                CGSTAmount = entity.CGSTAmount,
                SGSTAmount = entity.SGSTAmount,
                CESSAmount = entity.CESSAmount,

                DiscountAmount = entity.DiscountAmount,
                RoundOffAmount = entity.RoundOffAmount,
                TotalAmount = entity.TotalAmount,

                ITCEligibility = entity.ITCEligibility,
                PaymentStatus = entity.PaymentStatus,
                TransactionStatus = entity.TransactionStatus,

                Notes = entity.Notes,

                IsActive = entity.IsActive,
                IsDeleted = entity.IsDeleted,

                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy,

                Items = items.Select(MapItemResponse).ToList()
            };
        }

        // MAP ITEM RESPONSE
        private static GSTTransactionItemResponseDto MapItemResponse(
            GSTTransactionItem item)
        {
            return new GSTTransactionItemResponseDto
            {
                GSTTransactionItemId = item.GSTTransactionItemId,

                TenantId = item.TenantId,
                GSTTransactionId = item.GSTTransactionId,
                TaxGroupId = item.TaxGroupId,

                ItemDescription = item.ItemDescription,
                HSN_SAC = item.HSN_SAC,

                Quantity = item.Quantity,
                Unit = item.Unit,

                Rate = item.Rate,
                DiscountAmount = item.DiscountAmount,
                TaxableValue = item.TaxableValue,

                GSTRate = item.GSTRate,

                IGSTRate = item.IGSTRate,
                CGSTRate = item.CGSTRate,
                SGSTRate = item.SGSTRate,
                CESSRate = item.CESSRate,

                IGSTAmount = item.IGSTAmount,
                CGSTAmount = item.CGSTAmount,
                SGSTAmount = item.SGSTAmount,
                CESSAmount = item.CESSAmount,

                TotalAmount = item.TotalAmount,

                IsActive = item.IsActive,
                IsDeleted = item.IsDeleted,

                CreatedAt = item.CreatedAt,
                CreatedBy = item.CreatedBy,
                UpdatedAt = item.UpdatedAt,
                UpdatedBy = item.UpdatedBy
            };
        }

        // DECIMAL ROUNDING
        private static decimal Round(decimal value)
        {
            return Math.Round(
                value,
                2,
                MidpointRounding.AwayFromZero);
        }
    }
}
