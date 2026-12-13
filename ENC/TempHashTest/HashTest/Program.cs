using Microsoft.AspNetCore.Identity;

var hasher = new PasswordHasher<string>();
var password = "Admin@123456";
var hash = hasher.HashPassword(string.Empty, password);
Console.WriteLine(hash);