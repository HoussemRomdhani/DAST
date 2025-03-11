using WebApp.Models;
using WebApp.Repositories;

namespace WebApp.Services
{
    public class BookService
    {
        private readonly BookRepository repository;
        public BookService(BookRepository repository)
        {
            this.repository = repository;
        }
       
        public IEnumerable<Book> GetAll()
        {
            return repository.GetAll();
        }

        public Book? GetById(int id)
        {
            return  repository.GetById(id);
        }

        public void Add(Book book)
        {
            repository.Add(book);
        }

        public void Update(int id, Book book)
        {
             repository.Update(book);
        }

        public void Delete(int id)
        {
            repository.Delete(id);
        }
    }
}
