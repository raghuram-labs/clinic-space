namespace ClinicSpace.Application.DTO;

public sealed class SpaceRequestCreatedResponse
{
    public Guid RequestId { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
