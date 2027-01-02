using System.ComponentModel.DataAnnotations;

namespace ApiEcommerce.Models;

public class Category
{
    // Fields
    [Key] public int Id { get; set; }
    [Required] [MaxLength(80)] public string Name { get; set; } = string.Empty;
    [Required] public DateTime CreationDate { get; set; }
}