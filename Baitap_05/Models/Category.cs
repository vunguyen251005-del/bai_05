using System.ComponentModel.DataAnnotations;

namespace Baitap_05.Models;

public class Category
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Vui long nhap ten danh muc")]
    [StringLength(100)]
    [Display(Name = "Ten chu de")]
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
