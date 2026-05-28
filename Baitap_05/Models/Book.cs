using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace Baitap_05.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui long nhap ten sach")]
    [StringLength(150, ErrorMessage = "Ten sach khong qua 150 ky tu")]
    [Display(Name = "Ten sach")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui long nhap tac gia")]
    [StringLength(150, ErrorMessage = "Tac gia khong qua 150 ky tu")]
    [Display(Name = "Tac gia")]
    public string Author { get; set; } = string.Empty;

    [Range(1000, 100000000, ErrorMessage = "Gia sach phai tu 1.000 den 100.000.000")]
    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Gia bia")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Vui long nhap mo ta")]
    [Display(Name = "Mo ta")]
    public string Description { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Hinh anh")]
    public string Image { get; set; } = "default.svg";

    [Range(1, int.MaxValue, ErrorMessage = "Vui long chon chu de")]
    [Display(Name = "Chu de")]
    public int CategoryId { get; set; }

    [Display(Name = "Chu de")]
    public Category? Category { get; set; }

    [NotMapped]
    [Display(Name = "Hinh anh")]
    public IFormFile? ImageFile { get; set; }
}
