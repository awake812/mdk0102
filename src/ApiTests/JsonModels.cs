namespace ApiTests;

public sealed record Geo(string Lat, string Lng);
public sealed record Address(string Street, string Suite, string City, string Zipcode, Geo Geo);
public sealed record Company(string Name, string CatchPhrase, string Bs);
public sealed record UserDto(int Id, string Name, string Username, string Email,
    Address Address, string Phone, string Website, Company Company);
public sealed record PostDto(int UserId, int Id, string Title, string Body);
public sealed record TodoDto(int UserId, int Id, string Title, bool Completed);
