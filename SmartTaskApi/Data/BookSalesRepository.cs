using Microsoft.EntityFrameworkCore;
using SmartTaskApi.Models;

namespace SmartTaskApi.Data
{
    public class BookSalesRepository
    {
        private readonly TaskDbContext _context;

        public BookSalesRepository(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookSales>> GetAllAsync() =>
            await _context.BookSales
                .Include(s => s.Book)
                .ToListAsync();

        public async Task<BookSales?> GetByIdAsync(int id) =>
            await _context.BookSales
                .Include(s => s.Book)
                .FirstOrDefaultAsync(s => s.SaleID == id);

        public async Task<List<BookSales>> GetByBookIdAsync(int bookId) =>
            await _context.BookSales
                .Include(s => s.Book)
                .Where(s => s.BookID == bookId)
                .ToListAsync();

        public async Task<BookSales?> AddAsync(BookSales sale)
        {
            var book = await _context.BookInventory.FindAsync(sale.BookID);
            if (book == null) return null;

            if (book.StockQuantity < sale.QuantitySold)
                return null;

            book.StockQuantity -= sale.QuantitySold;

            _context.BookSales.Add(sale);
            await _context.SaveChangesAsync();
            return sale;
        }

        public async Task<BookSales?> UpdateAsync(int id, BookSales sale)
        {
            var existingSale = await _context.BookSales.FindAsync(id);
            if (existingSale == null) return null;

            existingSale.BookID = sale.BookID;
            existingSale.SaleDate = sale.SaleDate;
            existingSale.QuantitySold = sale.QuantitySold;
            existingSale.UnitPrice = sale.UnitPrice;
            existingSale.CustomerName = sale.CustomerName;
            existingSale.PaymentMethod = sale.PaymentMethod;

            await _context.SaveChangesAsync();
            return existingSale;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sale = await _context.BookSales.FindAsync(id);
            if (sale == null) return false;

            _context.BookSales.Remove(sale);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
