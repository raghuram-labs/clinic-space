namespace ClinicSpace.Application.DTO;

public sealed class SpaceRequestCreatedResponse
{
    public string RequestId { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
}
