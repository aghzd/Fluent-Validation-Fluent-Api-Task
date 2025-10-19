using Api_Start_EF_Task.Data;
using Api_Start_EF_Task.DTOs.Book;
using Api_Start_EF_Task.DTOs.Student;
using Api_Start_EF_Task.Models;
using Api_Start_EF_Task.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Api_Start_EF_Task.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;
        public BookService(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(BookCreateDto request)
        {
            Book book = new Book
            {
                Name = request.Name,
                Description = request.Description,
                Genre = request.Genre,
            };
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id, BookEditDto request)
        {
            var book = await _context.Books.FindAsync(id);
            book.Name = request.Name;
            book.Description = request.Description;
            book.Genre = request.Genre;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var response = await _context.Books.Select(s => new BookDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Genre = s.Genre
            }).OrderByDescending(m => m.Id).ToListAsync();
            return response;
        }

        public async Task<BookDto> GetByIdAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            var response = new BookDto
            {
                Id = book.Id,
                Name = book.Name,
                Description = book.Description,
                Genre = book.Genre
            };
            return response;
        }

        public async Task<IEnumerable<Book>> SearchAsync(string search)
        {
            var response = await _context.Books.Where(s => s.Name.Contains(search))
                                             .ToListAsync();
            return response;
        }
    }
}