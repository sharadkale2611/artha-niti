namespace ArthaNiti.Application.DTOs.Client;

public class ClientWorkflowDto
{
    public long ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string Status { get; set; } = "InProgress";
    public int ProgressPercent { get; set; }
    public List<ClientOnboardingStepDto> Steps { get; set; } = [];
}

public class ClientOnboardingStepDto
{
    public string StepCode { get; set; } = string.Empty;
    public string StepName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string Status { get; set; } = "NotStarted";
    public string? Notes { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CompletedBy { get; set; }
}

public class ClientWorkflowDecisionDto
{
    public string? StepCode { get; set; }
    public string? Note { get; set; }
}
