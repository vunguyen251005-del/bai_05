using Baitap_05.Data;
using Baitap_05.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Baitap_05.Controllers;

public class BooksController : Controller
{
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg"];
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public BooksController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> Index(int? categoryId)
    {
        ViewBag.Categories = await GetCategoryCountsAsync();
        ViewBag.SelectedCategoryId = categoryId;

        var books = _context.Books
            .Include(book => book.Category)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            books = books.Where(book => book.CategoryId == categoryId.Value);
        }

        return View(await books.OrderBy(book => book.Title).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        ViewBag.Categories = await GetCategoryCountsAsync();

        var book = await _context.Books
            .Include(book => book.Category)
            .FirstOrDefaultAsync(book => book.Id == id);

        return book == null ? NotFound() : View(book);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new Book());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        ValidateImage(book.ImageFile);

        if (ModelState.IsValid)
        {
            book.Image = await SaveImageAsync(book.ImageFile);
            _context.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await LoadCategoriesAsync(book.CategoryId);
        return View(book);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        await LoadCategoriesAsync(book.CategoryId);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id)
        {
            return NotFound();
        }

        var currentBook = await _context.Books.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (currentBook == null)
        {
            return NotFound();
        }

        ValidateImage(book.ImageFile);

        if (ModelState.IsValid)
        {
            try
            {
                book.Image = book.ImageFile == null ? currentBook.Image : await SaveImageAsync(book.ImageFile);
                _context.Update(book);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await BookExistsAsync(book.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        book.Image = currentBook.Image;
        await LoadCategoriesAsync(book.CategoryId);
        return View(book);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Books
            .Include(book => book.Category)
            .FirstOrDefaultAsync(book => book.Id == id);

        return book == null ? NotFound() : View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(int? selectedCategoryId = null)
    {
        ViewData["CategoryId"] = new SelectList(
            await _context.Categories.OrderBy(category => category.CategoryName).ToListAsync(),
            nameof(Category.CategoryId),
            nameof(Category.CategoryName),
            selectedCategoryId);
    }

    private async Task<List<Category>> GetCategoryCountsAsync()
    {
        return await _context.Categories
            .Include(category => category.Books)
            .OrderBy(category => category.CategoryName)
            .ToListAsync();
    }

    private void ValidateImage(IFormFile? imageFile)
    {
        if (imageFile == null)
        {
            return;
        }

        var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(extension))
        {
            ModelState.AddModelError(nameof(Book.ImageFile), "Chi chap nhan file anh jpg, jpeg, png, gif, webp hoac svg");
        }

        if (imageFile.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError(nameof(Book.ImageFile), "Dung luong anh khong qua 2MB");
        }
    }

    private async Task<string> SaveImageAsync(IFormFile? imageFile)
    {
        if (imageFile == null || imageFile.Length == 0)
        {
            return "default.svg";
        }

        var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var imageFolder = Path.Combine(_environment.WebRootPath, "Content", "ImageBooks");
        Directory.CreateDirectory(imageFolder);

        var filePath = Path.Combine(imageFolder, fileName);
        await using var stream = System.IO.File.Create(filePath);
        await imageFile.CopyToAsync(stream);

        return fileName;
    }

    private Task<bool> BookExistsAsync(int id)
    {
        return _context.Books.AnyAsync(book => book.Id == id);
    }
}
