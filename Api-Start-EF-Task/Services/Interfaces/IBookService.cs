using Api_Start_EF_Task.DTOs.Book;
using Api_Start_EF_Task.DTOs.Student;
using Api_Start_EF_Task.Models;

namespace Api_Start_EF_Task.Services.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<IEnumerable<Book>> SearchAsync(string search);
        Task<BookDto> GetByIdAsync(int id);
        Task CreateAsync(BookCreateDto request);
        Task EditAsync(int id, BookEditDto request);
        Task DeleteAsync(int id);
    }
}
