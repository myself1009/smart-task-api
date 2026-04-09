using Microsoft.EntityFrameworkCore;
using SmartTaskApi.Models;

namespace SmartTaskApi.Data
{
    public class BookInventoryRepository
    {
        private readonly TaskDbContext _context;

        public BookInventoryRepository(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookInventory>> GetAllAsync() => 
            await _context.BookInventory.ToListAsync();

        public async Task<BookInventory?> GetByIdAsync(int id) =>
            await _context.BookInventory.FindAsync(id);

        public async Task<List<BookInventory>> GetByCategoryAsync(string category) =>
            await _context.BookInventory
                .Where(b => b.Category.ToLower() == category.ToLower())
                .ToListAsync();

        public async Task<List<BookInventory>> GetByGenreAsync(string genre) =>
            await _context.BookInventory
                .Where(b => b.Genre != null && b.Genre.ToLower() == genre.ToLower())
                .ToListAsync();

        public async Task<BookInventory> AddAsync(BookInventory book)
        {
            _context.BookInventory.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<BookInventory?> UpdateAsync(int id, BookInventory book)
        {
            var existingBook = await _context.BookInventory.FindAsync(id);
            if (existingBook == null) return null;

            existingBook.BookName = book.BookName;
            existingBook.Category = book.Category;
            existingBook.Genre = book.Genre;
            existingBook.Year = book.Year;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;
            existingBook.StockQuantity = book.StockQuantity;

            await _context.SaveChangesAsync();
            return existingBook;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _context.BookInventory.FindAsync(id);
            if (book == null) return false;

            _context.BookInventory.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
