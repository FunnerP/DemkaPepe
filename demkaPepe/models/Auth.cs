using System;
using System.Collections.Generic;

namespace demkaPepe.models;

public class Auth
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string Password { get; set; } = null!;
}
