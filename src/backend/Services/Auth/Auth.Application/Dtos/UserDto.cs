namespace Auth.Application.Dtos;

public sealed record UserDto {
    public Guid         Id        { get; set; }
    public string       UserName  { get; set; } = default!;
    public string       Email     { get; set; } = default!;
    public string       FullName  { get; set; } = default!;
    public string       FirstName { get; set; } = default!;
    public string       LastName  { get; set; } = default!;
    public List<string> Roles     { get; set; } = new();
    public List<string> Policies  { get; set; } = new();
}