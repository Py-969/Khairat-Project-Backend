using System.ComponentModel.DataAnnotations;

public class User
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? PasswordHash { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    //public string? PhoneNumber { get; set; }
}
public class Product
{
    [Key]              // Primary key
    public int Id { get; set; }

    public string Name { get; set; }

    public decimal Price { get; set; }
}