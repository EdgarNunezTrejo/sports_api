namespace sports_api.DTOs;

public class PlayerResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public bool IsLeader { get; set; }
    public Guid TeamId { get; set; }
    public Guid? PositionId { get; set; }
    public string? PositionName { get; set; }
    public string Status {get; set;} = string.Empty;
}

public class CreatePlayerDto
{
    public string Name { get; set; } = null!;
    public bool IsLeader { get; set; }
    public Guid TeamId { get; set; }
    public Guid? PositionId { get; set; }
}