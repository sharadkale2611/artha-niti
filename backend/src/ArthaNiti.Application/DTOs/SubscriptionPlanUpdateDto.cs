namespace ArthaNiti.Application.DTOs;

public class SubscriptionPlanUpdateDto : SubscriptionPlanCreateDto
{
    public bool IsActive { get; set; } = true;
}
