
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.DTOs.Client;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Services
{
    public class ClientService : IClientService
    {
        private readonly ArthaNitiDbContext _context;

        public ClientService(ArthaNitiDbContext context)
        {
            _context = context;
        }

        public async Task<List<ClientStageDto>> GetStagesAsync(long tenantId)
        {
            return await _context.OnboardingStages
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.SortOrder)
                .Select(x => new ClientStageDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Code = x.Code,
                    SortOrder = x.SortOrder,
                    ProgressPercent = x.ProgressPercent,
                    IsActive = x.IsActive
                })
                .ToListAsync();
        }

        public async Task<List<ClientGroupDto>> GetGroupsAsync(long tenantId)
        {
            return await _context.ClientGroups
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.IsActive &&
                    !x.IsDeleted)
                .OrderBy(x => x.Name)
                .Select(x => new ClientGroupDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                })
                .ToListAsync();
        }

        public async Task<List<ClientAssignedUserDto>> GetAssignedUsersAsync(long tenantId)
        {
            var tenantUsers = await _context.TenantUsers
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.IsActive &&
                    !x.IsDeleted)
                .ToListAsync();

            var userIds = tenantUsers
                .Select(x => x.UserId)
                .Distinct()
                .ToList();

            var appUsers = await _context.Users
                .AsNoTracking()
                .Where(x => userIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x);

            return tenantUsers
                .Select(x =>
                {
                    appUsers.TryGetValue(x.UserId, out var appUser);
                    return new ClientAssignedUserDto
                    {
                        TenantUserId = x.TenantUserId,
                        UserId = x.UserId,
                        FullName = appUser?.FullName ?? appUser?.Email ?? x.UserId,
                        Email = appUser?.Email ?? string.Empty,
                        IsActive = x.IsActive
                    };
                })
                .OrderBy(x => x.FullName)
                .ToList();
        }

        // ==========================================
        // GET ALL CLIENTS WITH FILTERS
        // ==========================================

        public async Task<List<ResponseClientDto>> GetAllAsync(
            long tenantId,
            string? search,
            long? stageId,
            long? assignedTo,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var query = _context.Clients
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                query = query.Where(x =>
                    x.Name.Contains(term) ||
                    x.FileNo.Contains(term) ||
                    (x.Email != null && x.Email.Contains(term)) ||
                    (x.Phone != null && x.Phone.Contains(term)) ||
                    _context.Cities.Any(city =>
                        city.CityId == x.CityId &&
                        city.CityName.Contains(term) &&
                        !city.IsDeleted));
            }

            // Month Filter
            if (month.HasValue)
            {
                query = query.Where(x =>
                    x.CreatedAt.Month == month.Value);
            }

            // Year Filter
            if (year.HasValue)
            {
                query = query.Where(x =>
                    x.CreatedAt.Year == year.Value);
            }

            // Custom Date Range
            if (fromDate.HasValue)
            {
                query = query.Where(x =>
                    x.CreatedAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);

                query = query.Where(x =>
                    x.CreatedAt < endDate);
            }

            var clients = await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            var clientIds = clients.Select(x => x.Id).ToList();

            var onboardingQuery = _context.ClientOnboardings
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted &&
                    clientIds.Contains(x.ClientId));

            // Stage Filter
            if (stageId.HasValue)
            {
                onboardingQuery = onboardingQuery.Where(x =>
                    x.StageId == stageId.Value);
            }

            // Assigned To Filter
            if (assignedTo.HasValue)
            {
                onboardingQuery = onboardingQuery.Where(x =>
                    x.AssignedTo == assignedTo.Value);
            }

            var onboardings = await onboardingQuery.ToListAsync();

            var stageIds = onboardings
                .Select(x => x.StageId)
                .Distinct()
                .ToList();

            var stages = await _context.OnboardingStages
                .AsNoTracking()
                .Where(x => stageIds.Contains(x.Id))
                .ToListAsync();

            var result = new List<ResponseClientDto>();

            foreach (var client in clients)
            {
                var onboarding = onboardings
                    .FirstOrDefault(x => x.ClientId == client.Id);

                // If stage or assigned filter is selected,
                // exclude clients without matching onboarding.
                if ((stageId.HasValue || assignedTo.HasValue)
                    && onboarding == null)
                {
                    continue;
                }

                var stage = onboarding == null
                    ? null
                    : stages.FirstOrDefault(x =>
                        x.Id == onboarding.StageId);

                result.Add(MapToResponse(client, onboarding, stage));
            }

            return await PopulateNamesAsync(result, tenantId);
        }

        // ==========================================
        // GET MY CLIENTS
        // ==========================================

        // ==========================================
        // GET MY CLIENTS
        // ==========================================

        public async Task<List<ResponseClientDto>> GetMyClientsAsync(
            long tenantId,
            string userId)
        {
            var tenantUser = await _context.TenantUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.TenantId == tenantId &&
                    x.UserId == userId &&
                    !x.IsDeleted &&
                    x.IsActive);

            if (tenantUser == null && long.TryParse(userId, out long numericUserId))
            {
                tenantUser = await _context.TenantUsers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.TenantId == tenantId &&
                        x.TenantUserId == numericUserId &&
                        !x.IsDeleted &&
                        x.IsActive);
            }

            if (tenantUser == null)
                return new List<ResponseClientDto>();

            var assignedUserId = (long)tenantUser.TenantUserId;

            var clientIds = await _context.ClientOnboardings
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.AssignedTo == assignedUserId &&
                    !x.IsDeleted)
                .Select(x => x.ClientId)
                .Distinct()
                .ToListAsync();

            var directlyAssignedClientIds = await _context.Clients
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.AssignedTo == assignedUserId &&
                    !x.IsDeleted)
                .Select(x => x.Id)
                .Distinct()
                .ToListAsync();

            clientIds = clientIds
                .Union(directlyAssignedClientIds)
                .Distinct()
                .ToList();

            var clients = await _context.Clients
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    clientIds.Contains(x.Id) &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return await MapClientsAsync(clients, tenantId);
        }

        // ==========================================
        // AWAITING SIGN OFF
        // ==========================================

        public async Task<List<ResponseClientDto>>
            GetAwaitingSignOffAsync(long tenantId)
        {
            var clientIds = await _context.ClientOnboardings
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.OnboardingStatus == "AwaitingSignOff" &&
                    !x.IsDeleted)
                .Select(x => x.ClientId)
                .Distinct()
                .ToListAsync();

            var clients = await _context.Clients
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    clientIds.Contains(x.Id) &&
                    !x.IsDeleted)
                .ToListAsync();

            return await MapClientsAsync(clients, tenantId);
        }

        // ==========================================
        // GET CLIENT BY ID
        // ==========================================

        public async Task<ResponseClientDto?> GetByIdAsync(
            long id,
            long tenantId)
        {
            var client = await _context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (client == null)
                return null;

            var onboarding = await _context.ClientOnboardings
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.ClientId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            OnboardingStage? stage = null;

            if (onboarding != null)
            {
                stage = await _context.OnboardingStages
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.Id == onboarding.StageId);
            }

            var response = MapToResponse(client, onboarding, stage);
            return (await PopulateNamesAsync(
                new List<ResponseClientDto> { response },
                tenantId))[0];
        }

        // ==========================================
        // CREATE CLIENT
        // ==========================================

        public async Task<ResponseClientDto> CreateAsync(
            ClientCreateDto dto,
            long tenantId,
            string? userId)
        {
            var fileNo = dto.FileNo?.Trim() ?? string.Empty;
            var name = dto.Name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(fileNo) ||
                string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "File number and client name are required.");
            }

            var fileNoExists = await _context.Clients
                .AnyAsync(x =>
                    x.TenantId == tenantId &&
                    x.FileNo == fileNo &&
                    !x.IsDeleted);

            if (fileNoExists)
            {
                throw new InvalidOperationException(
                    "Client file number already exists.");
            }

            ValidateClient(dto.ClientType, dto.ReturnFrequency, dto.Status);
            await ValidateClientReferencesAsync(
                tenantId,
                dto.StateId,
                dto.CityId,
                dto.GroupId,
                dto.AssignedTo);

            var stage = await _context.OnboardingStages
                .FirstOrDefaultAsync(x =>
                    x.Code == "VERIFICATION" &&
                    x.IsActive);

            if (stage == null)
            {
                throw new InvalidOperationException(
                    "No valid onboarding stage found.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var client = new Client
            {
                TenantId = tenantId,
                FileNo = fileNo,
                Name = name,
                ClientType = dto.ClientType,
                PAN = dto.PAN,
                GSTIN = dto.GSTIN,
                TAN = dto.TAN,
                CIN = dto.CIN,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                StateId = dto.StateId,
                CityId = dto.CityId,
                GroupId = dto.GroupId,
                AssignedTo = dto.AssignedTo,
                ServiceName = dto.ServiceName,
                ReturnFrequency = dto.ReturnFrequency,
                Status = dto.Status,
                CreatedAt = DateTime.Now,
                CreatedBy = userId
            };

            await _context.Clients.AddAsync(client);

            await _context.SaveChangesAsync();

            var onboarding = new ClientOnboarding
            {
                TenantId = tenantId,
                ClientId = client.Id,
                StageId = stage.Id,
                ProgressPercent = 33,
                AssignedTo = dto.AssignedTo,
                OnboardingStatus = "InProgress",
                CreatedAt = DateTime.Now,
                CreatedBy = userId
            };

            await _context.ClientOnboardings.AddAsync(onboarding);

            await _context.SaveChangesAsync();
            var now = DateTime.Now;
            _context.ClientOnboardingSteps.AddRange(
                new ClientOnboardingStep
                {
                    TenantId = tenantId,
                    ClientId = client.Id,
                    StepCode = "BASIC_INFO",
                    StepName = "Basic Information",
                    SortOrder = 10,
                    Status = "Completed",
                    CreatedAt = now,
                    CreatedBy = userId,
                    StartedAt = now,
                    StartedBy = userId,
                    CompletedAt = now,
                    CompletedBy = userId
                },
                new ClientOnboardingStep
                {
                    TenantId = tenantId,
                    ClientId = client.Id,
                    StepCode = "VERIFICATION",
                    StepName = "Verification",
                    SortOrder = 20,
                    Status = "InProgress",
                    CreatedAt = now,
                    CreatedBy = userId,
                    StartedAt = now,
                    StartedBy = userId
                },
                new ClientOnboardingStep
                {
                    TenantId = tenantId,
                    ClientId = client.Id,
                    StepCode = "APPROVAL",
                    StepName = "Approval",
                    SortOrder = 30,
                    Status = "NotStarted",
                    CreatedAt = now,
                    CreatedBy = userId
                });
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var response = MapToResponse(client, onboarding, stage);
            return (await PopulateNamesAsync(
                new List<ResponseClientDto> { response },
                tenantId))[0];
        }

        // ==========================================
        // UPDATE CLIENT
        // ==========================================

        public async Task<ResponseClientDto?> UpdateAsync(
            long id,
            ClientUpdateDto dto,
            long tenantId,
            string? userId)
        {
            var client = await _context.Clients
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (client == null)
                return null;

            var onboardingRecord = await _context.ClientOnboardings
                .FirstOrDefaultAsync(x =>
                    x.ClientId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (onboardingRecord == null)
            {
                throw new InvalidOperationException(
                    "Client onboarding workflow is not initialized.");
            }

            if (onboardingRecord.OnboardingStatus != "InProgress")
            {
                throw new InvalidOperationException(
                    "Client details can only be edited while onboarding is in progress.");
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ArgumentException("Client name is required.");
            }

            await ValidateClientReferencesAsync(
                tenantId,
                dto.StateId,
                dto.CityId,
                dto.GroupId,
                dto.AssignedTo);

            ValidateClient(dto.ClientType, dto.ReturnFrequency, dto.Status);

            client.Name = dto.Name.Trim();
            client.ClientType = dto.ClientType;
            client.PAN = dto.PAN;
            client.GSTIN = dto.GSTIN;
            client.TAN = dto.TAN;
            client.CIN = dto.CIN;
            client.Email = dto.Email;
            client.Phone = dto.Phone;
            client.Address = dto.Address;
            client.StateId = dto.StateId;
            client.CityId = dto.CityId;
            client.GroupId = dto.GroupId;
            client.AssignedTo = dto.AssignedTo;
            client.ServiceName = dto.ServiceName;
            client.ReturnFrequency = dto.ReturnFrequency;
            client.Status = dto.Status;

            client.UpdatedAt = DateTime.Now;
            client.UpdatedBy = userId;

            onboardingRecord.AssignedTo = dto.AssignedTo;
            onboardingRecord.UpdatedAt = DateTime.Now;
            onboardingRecord.UpdatedBy = userId;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id, tenantId);
        }

        // ==========================================
        // SOFT DELETE CLIENT
        // ==========================================

        public async Task<bool> DeleteAsync(
            long id,
            long tenantId,
            string? userId)
        {
            var client = await _context.Clients
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (client == null)
                return false;

            client.IsDeleted = true;
            client.DeletedAt = DateTime.Now;
            client.DeletedBy = userId;
            client.UpdatedAt = DateTime.Now;
            client.UpdatedBy = userId;

            var onboardings = await _context.ClientOnboardings
                .Where(x =>
                    x.ClientId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .ToListAsync();

            foreach (var onboarding in onboardings)
            {
                onboarding.IsDeleted = true;
                onboarding.UpdatedAt = DateTime.Now;
                onboarding.UpdatedBy = userId;
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ClientWorkflowDto?> GetWorkflowAsync(
            long clientId,
            long tenantId)
        {
            var workflow = await LoadWorkflowEntitiesAsync(clientId, tenantId);
            return workflow == null ? null : MapWorkflow(workflow.Value);
        }

        public async Task<ClientWorkflowDto?> VerifyAsync(
            long clientId,
            long tenantId,
            string? note,
            string? userId)
        {
            var decisionNote = NormalizeWorkflowNote(note, required: false);
            var workflow = await LoadWorkflowEntitiesAsync(clientId, tenantId);
            if (workflow == null)
                return null;

            var data = workflow.Value;
            var verification = data.Steps.FirstOrDefault(x =>
                x.StepCode == "VERIFICATION");
            var approval = data.Steps.FirstOrDefault(x =>
                x.StepCode == "APPROVAL");

            if (data.Onboarding.OnboardingStatus != "InProgress" ||
                verification?.Status != "InProgress" ||
                approval == null)
            {
                throw new InvalidOperationException(
                    "Verification is not the active onboarding step.");
            }

            var now = DateTime.Now;
            verification.Status = "Completed";
            verification.CompletedAt = now;
            verification.CompletedBy = userId;
            verification.Notes = decisionNote;
            approval.Status = "InProgress";
            approval.StartedAt = now;
            approval.StartedBy = userId;
            data.Onboarding.StageId = await GetStageIdAsync("APPROVAL");
            data.Onboarding.ProgressPercent = 67;
            data.Onboarding.UpdatedAt = now;
            data.Onboarding.UpdatedBy = userId;
            await _context.SaveChangesAsync();

            return MapWorkflow(data);
        }

        public async Task<ClientWorkflowDto?> ApproveAsync(
            long clientId,
            long tenantId,
            string? note,
            string? userId)
        {
            var decisionNote = NormalizeWorkflowNote(note, required: false);
            var workflow = await LoadWorkflowEntitiesAsync(clientId, tenantId);
            if (workflow == null)
                return null;

            var data = workflow.Value;
            var approval = data.Steps.FirstOrDefault(x =>
                x.StepCode == "APPROVAL");
            if (data.Onboarding.OnboardingStatus != "InProgress" ||
                approval?.Status != "InProgress")
            {
                throw new InvalidOperationException(
                    "Approval is not the active onboarding step.");
            }

            var now = DateTime.Now;
            approval.Status = "Completed";
            approval.CompletedAt = now;
            approval.CompletedBy = userId;
            approval.Notes = decisionNote;
            data.Onboarding.StageId = await GetStageIdAsync("APPROVAL");
            data.Onboarding.ProgressPercent = 100;
            data.Onboarding.OnboardingStatus = "AwaitingSignOff";
            data.Onboarding.UpdatedAt = now;
            data.Onboarding.UpdatedBy = userId;
            await _context.SaveChangesAsync();

            return MapWorkflow(data);
        }

        public async Task<ClientWorkflowDto?> RejectAsync(
            long clientId,
            long tenantId,
            string stepCode,
            string note,
            string? userId)
        {
            var rejectionNote = NormalizeWorkflowNote(note, required: true);

            var workflow = await LoadWorkflowEntitiesAsync(clientId, tenantId);
            if (workflow == null)
                return null;

            var data = workflow.Value;
            var code = stepCode.Trim().ToUpperInvariant();
            var step = data.Steps.FirstOrDefault(x => x.StepCode == code);
            if ((code != "VERIFICATION" && code != "APPROVAL") ||
                step?.Status != "InProgress" ||
                data.Onboarding.OnboardingStatus != "InProgress")
            {
                throw new InvalidOperationException(
                    "Only the active verification or approval step can be rejected.");
            }

            var now = DateTime.Now;
            step.Status = "Rejected";
            step.Notes = rejectionNote;
            step.RejectedAt = now;
            step.RejectedBy = userId;
            data.Onboarding.StageId = await GetStageIdAsync(code);
            data.Onboarding.ProgressPercent = code == "VERIFICATION" ? (byte)33 : (byte)67;
            data.Onboarding.OnboardingStatus = "Rejected";
            data.Onboarding.CompletedAt = null;
            data.Onboarding.UpdatedAt = now;
            data.Onboarding.UpdatedBy = userId;
            await _context.SaveChangesAsync();

            return MapWorkflow(data);
        }

        public async Task<ClientWorkflowDto?> ReopenAsync(
            long clientId,
            long tenantId,
            string stepCode,
            string? userId)
        {
            var workflow = await LoadWorkflowEntitiesAsync(clientId, tenantId);
            if (workflow == null)
                return null;

            var data = workflow.Value;
            var code = stepCode.Trim().ToUpperInvariant();
            var step = data.Steps.FirstOrDefault(x => x.StepCode == code);
            if (data.Onboarding.OnboardingStatus != "Rejected" ||
                (code != "VERIFICATION" && code != "APPROVAL") ||
                step?.Status != "Rejected")
            {
                throw new InvalidOperationException(
                    "Only the rejected onboarding step can be reopened.");
            }

            var now = DateTime.Now;
            step.Status = "InProgress";
            step.RejectedAt = null;
            step.RejectedBy = null;
            step.CompletedAt = null;
            step.CompletedBy = null;
            step.StartedAt = now;
            step.StartedBy = userId;

            foreach (var laterStep in data.Steps.Where(x =>
                x.SortOrder > step.SortOrder))
            {
                laterStep.Status = "NotStarted";
                laterStep.StartedAt = null;
                laterStep.StartedBy = null;
                laterStep.CompletedAt = null;
                laterStep.CompletedBy = null;
                laterStep.RejectedAt = null;
                laterStep.RejectedBy = null;
            }

            data.Onboarding.StageId = await GetStageIdAsync(code);
            data.Onboarding.ProgressPercent = code == "VERIFICATION" ? (byte)33 : (byte)67;
            data.Onboarding.OnboardingStatus = "InProgress";
            data.Onboarding.CompletedAt = null;
            data.Onboarding.UpdatedAt = now;
            data.Onboarding.UpdatedBy = userId;
            await _context.SaveChangesAsync();

            return MapWorkflow(data);
        }

        // ==========================================
        // CLIENT SIGN OFF
        // ==========================================

        public async Task<bool> SignOffAsync(
            long clientId,
            long tenantId,
            string? userId)
        {
            var onboarding = await _context.ClientOnboardings
                .FirstOrDefaultAsync(x =>
                    x.ClientId == clientId &&
                    x.TenantId == tenantId &&
                    x.OnboardingStatus == "AwaitingSignOff" &&
                    !x.IsDeleted);

            if (onboarding == null)
                return false;

            var approvalComplete = await _context.ClientOnboardingSteps
                .AnyAsync(x =>
                    x.ClientId == clientId &&
                    x.TenantId == tenantId &&
                    x.StepCode == "APPROVAL" &&
                    x.Status == "Completed");
            if (!approvalComplete)
                return false;

            var now = DateTime.Now;
            onboarding.OnboardingStatus = "Completed";
            onboarding.CompletedAt = now;
            onboarding.SignedOffAt = now;
            onboarding.SignedOffBy = userId;
            onboarding.UpdatedAt = now;
            onboarding.UpdatedBy = userId;

            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<(Client Client, ClientOnboarding Onboarding,
            List<ClientOnboardingStep> Steps)?> LoadWorkflowEntitiesAsync(
            long clientId,
            long tenantId)
        {
            var client = await _context.Clients
                .FirstOrDefaultAsync(x =>
                    x.Id == clientId &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);
            if (client == null)
                return null;

            var onboarding = await _context.ClientOnboardings
                .FirstOrDefaultAsync(x =>
                    x.ClientId == clientId &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);
            if (onboarding == null)
                return null;

            var steps = await _context.ClientOnboardingSteps
                .Where(x =>
                    x.ClientId == clientId &&
                    x.TenantId == tenantId)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
            return (client, onboarding, steps);
        }

        private async Task<long> GetStageIdAsync(string code)
        {
            var stageId = await _context.OnboardingStages
                .Where(x => x.Code == code && x.IsActive)
                .Select(x => (long?)x.Id)
                .FirstOrDefaultAsync();
            return stageId ?? throw new InvalidOperationException(
                $"The active onboarding stage '{code}' is not configured.");
        }

        private static string? NormalizeWorkflowNote(
            string? note,
            bool required)
        {
            var normalized = note?.Trim();
            if (required && string.IsNullOrWhiteSpace(normalized))
                throw new ArgumentException("A rejection reason is required.");

            if (normalized?.Length > 1000)
                throw new ArgumentException(
                    "Workflow notes cannot exceed 1000 characters.");

            return string.IsNullOrWhiteSpace(normalized) ? null : normalized;
        }

        private static ClientWorkflowDto MapWorkflow(
            (Client Client, ClientOnboarding Onboarding,
                List<ClientOnboardingStep> Steps) workflow)
        {
            return new ClientWorkflowDto
            {
                ClientId = workflow.Client.Id,
                ClientName = workflow.Client.Name,
                Status = workflow.Onboarding.OnboardingStatus,
                ProgressPercent = workflow.Onboarding.ProgressPercent,
                Steps = workflow.Steps.Select(step => new ClientOnboardingStepDto
                {
                    StepCode = step.StepCode,
                    StepName = step.StepName,
                    SortOrder = step.SortOrder,
                    Status = step.Status,
                    Notes = step.Notes,
                    CompletedAt = step.CompletedAt,
                    CompletedBy = step.CompletedBy
                }).ToList()
            };
        }

        // ==========================================
        // PRIVATE: MAP CLIENT LIST
        // ==========================================

        private async Task<List<ResponseClientDto>> MapClientsAsync(
            List<Client> clients,
            long tenantId)
        {
            if (clients.Count == 0)
                return new List<ResponseClientDto>();

            var ids = clients.Select(x => x.Id).ToList();

            var onboardings = await _context.ClientOnboardings
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    ids.Contains(x.ClientId) &&
                    !x.IsDeleted)
                .ToListAsync();

            var stageIds = onboardings
                .Select(x => x.StageId)
                .Distinct()
                .ToList();

            var stages = await _context.OnboardingStages
                .AsNoTracking()
                .Where(x => stageIds.Contains(x.Id))
                .ToListAsync();

            var responses = clients.Select(client =>
            {
                var onboarding = onboardings
                    .FirstOrDefault(x => x.ClientId == client.Id);

                var stage = onboarding == null
                    ? null
                    : stages.FirstOrDefault(x =>
                        x.Id == onboarding.StageId);

                return MapToResponse(client, onboarding, stage);

            }).ToList();

            return await PopulateNamesAsync(responses, tenantId);
        }

        private async Task<List<ResponseClientDto>> PopulateNamesAsync(
            List<ResponseClientDto> responses,
            long tenantId)
        {
            if (responses.Count == 0)
                return responses;

            var cityIds = responses
                .Where(x => x.CityId.HasValue)
                .Select(x => x.CityId!.Value)
                .Distinct()
                .ToList();

            var cities = cityIds.Count == 0
                ? new Dictionary<int, string>()
                : await _context.Cities
                    .AsNoTracking()
                    .Where(x => cityIds.Contains(x.CityId) && !x.IsDeleted)
                    .ToDictionaryAsync(x => x.CityId, x => x.CityName);

            var tenantUserIds = responses
                .Where(x => x.AssignedTo.HasValue)
                .Select(x => x.AssignedTo!.Value)
                .Distinct()
                .ToList();

            var tenantUsers = tenantUserIds.Count == 0
                ? new List<TenantUser>()
                : await _context.TenantUsers
                    .AsNoTracking()
                    .Where(x => x.TenantId == tenantId &&
                                tenantUserIds.Contains(x.TenantUserId) &&
                                !x.IsDeleted)
                    .ToListAsync();

            var userIds = tenantUsers
                .Select(x => x.UserId)
                .Distinct()
                .ToList();

            var appUsers = userIds.Count == 0
                ? new Dictionary<string, string>()
                : await _context.Users
                    .AsNoTracking()
                    .Where(x => userIds.Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id, x => x.FullName);

            var stateIds = responses
                .Where(x => x.StateId.HasValue)
                .Select(x => x.StateId!.Value)
                .Distinct()
                .ToList();

            var states = stateIds.Count == 0
                ? new Dictionary<int, string>()
                : await _context.States
                    .AsNoTracking()
                    .Where(x => stateIds.Contains(x.StateId) && !x.IsDeleted)
                    .ToDictionaryAsync(x => x.StateId, x => x.StateName);

            var groupIds = responses
                .Where(x => x.GroupId.HasValue)
                .Select(x => x.GroupId!.Value)
                .Distinct()
                .ToList();

            var groups = groupIds.Count == 0
                ? new Dictionary<long, string>()
                : await _context.ClientGroups
                    .AsNoTracking()
                    .Where(x =>
                        x.TenantId == tenantId &&
                        groupIds.Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id, x => x.Name);

            foreach (var response in responses)
            {
                if (response.CityId.HasValue &&
                    cities.TryGetValue(response.CityId.Value, out var cityName))
                {
                    response.CityName = cityName;
                }

                if (response.AssignedTo.HasValue)
                {
                    var tenantUser = tenantUsers.FirstOrDefault(x =>
                        x.TenantUserId == response.AssignedTo.Value);

                    if (tenantUser != null &&
                        appUsers.TryGetValue(tenantUser.UserId, out var assignedName))
                    {
                        response.AssignedToName = assignedName;
                    }
                }

                if (response.StateId.HasValue &&
                    states.TryGetValue(response.StateId.Value, out var stateName))
                {
                    response.StateName = stateName;
                }

                if (response.GroupId.HasValue &&
                    groups.TryGetValue(response.GroupId.Value, out var groupName))
                {
                    response.GroupName = groupName;
                }
            }

            return responses;
        }

        private async Task ValidateClientReferencesAsync(
            long tenantId,
            int? stateId,
            int? cityId,
            long? groupId,
            long? assignedTo)
        {
            if (stateId.HasValue &&
                !await _context.States.AnyAsync(x =>
                    x.StateId == stateId.Value &&
                    x.IsActive &&
                    !x.IsDeleted))
            {
                throw new ArgumentException("Select an active state.");
            }

            if (cityId.HasValue)
            {
                var city = await _context.Cities
                    .AsNoTracking()
                    .Where(x =>
                        x.CityId == cityId.Value &&
                        x.IsActive &&
                        !x.IsDeleted)
                    .Select(x => new { x.StateId })
                    .FirstOrDefaultAsync();

                if (city == null ||
                    !stateId.HasValue ||
                    city.StateId != stateId.Value)
                {
                    throw new ArgumentException(
                        "Select an active city belonging to the selected state.");
                }
            }

            if (groupId.HasValue &&
                !await _context.ClientGroups.AnyAsync(x =>
                    x.Id == groupId.Value &&
                    x.TenantId == tenantId &&
                    x.IsActive &&
                    !x.IsDeleted))
            {
                throw new ArgumentException(
                    "Select an active client group for this tenant.");
            }

            if (assignedTo.HasValue &&
                !await _context.TenantUsers.AnyAsync(x =>
                    x.TenantUserId == assignedTo.Value &&
                    x.TenantId == tenantId &&
                    x.IsActive &&
                    !x.IsDeleted))
            {
                throw new ArgumentException(
                    "Select an active assigned user for this tenant.");
            }
        }

        // ==========================================
        // PRIVATE: RESPONSE MAPPING
        // ==========================================

        private static ResponseClientDto MapToResponse(
            Client client,
            ClientOnboarding? onboarding,
            OnboardingStage? stage)
        {
            return new ResponseClientDto
            {
                Id = client.Id,
                TenantId = client.TenantId,
                FileNo = client.FileNo,
                Name = client.Name,
                ClientType = client.ClientType,
                PAN = client.PAN,
                GSTIN = client.GSTIN,
                TAN = client.TAN,
                CIN = client.CIN,
                Email = client.Email,
                Phone = client.Phone,
                Address = client.Address,
                StateId = client.StateId,
                CityId = client.CityId,
                GroupId = client.GroupId,
                AssignedTo = client.AssignedTo,
                ServiceName = client.ServiceName,
                ReturnFrequency = client.ReturnFrequency,
                Status = client.Status,

                OnboardingId = onboarding?.Id,
                StageId = onboarding?.StageId,
                CurrentStage = stage?.Name,
                ProgressPercent =
                    onboarding?.ProgressPercent ?? 0,

                OnboardingStatus =
                    onboarding?.OnboardingStatus ?? "InProgress",

                CompletedAt = onboarding?.CompletedAt,
                SignedOffAt = onboarding?.SignedOffAt,

                CreatedAt = client.CreatedAt,
                CreatedBy = client.CreatedBy,
                UpdatedAt = client.UpdatedAt,
                UpdatedBy = client.UpdatedBy
            };
        }

        // ==========================================
        // PRIVATE: VALIDATION
        // ==========================================

        private static void ValidateClient(
            string clientType,
            string frequency,
            string status)
        {
            var validTypes = new[]
            {
                "Company", "Firm", "Individual", "Trust", "LLP"
            };

            var validFrequencies = new[]
            {
                "Monthly", "Quarterly", "Yearly"
            };

            var validStatuses = new[]
            {
                "Active", "Inactive"
            };

            if (!validTypes.Contains(clientType))
                throw new ArgumentException("Invalid client type.");

            if (!validFrequencies.Contains(frequency))
                throw new ArgumentException("Invalid return frequency.");

            if (!validStatuses.Contains(status))
                throw new ArgumentException("Invalid client status.");
        }
    }
}
