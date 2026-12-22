using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

public sealed record User(int Id, string Name, string Email);

public sealed class UserRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; init; } = "";

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = "";
}
