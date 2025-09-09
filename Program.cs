var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/login", (LoginDTO loginDTO) => {
    // Handle login logic here
    if (loginDTO.Email == "admin" && loginDTO.Password == "password") {
        return Results.Ok("Login successful");
    } else {
        return Results.Unauthorized();
    }
});

app.Run();

public class LoginDTO {
    public required string Email { get; set; }
    public required string Password { get; set; }
}