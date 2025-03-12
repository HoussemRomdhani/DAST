using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Controllers;

[Authorize]
public class BookController : Controller
{
    private readonly BookService bookService;
    public BookController(BookService bookService)
    {
       this.bookService = bookService;
    }

    public ActionResult Index()
    {
        IEnumerable<Book> books = bookService.GetAll();
       
        return View(books);
    }

    public ActionResult Details(int id)
    {
        Book? book = bookService.GetById(id);
      
        if (book == null)
        {
            return NotFound();
        }
        return View(book);
    }

    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
 //   [ValidateAntiForgeryToken]
    public ActionResult Create(Book book)
    {
        try
        {
             bookService.Add(book);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            return View();
        }
    }

    public ActionResult Edit(int id)
    {
        Book? book = bookService.GetById(id);

        if (book == null)
        {
            return NotFound();
        }
        return View(book);
    }

    [HttpPost]
  //  [ValidateAntiForgeryToken]
    public ActionResult Edit(int id, Book book)
    {
        try
        {
            bookService.Update(id, book);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            return View();
        }
    }

    public ActionResult Delete(int id)
    {
        Book? book = bookService.GetById(id);

        if (book == null)
        {
            return NotFound();
        }
        return View(book);
    }

    [HttpPost]
  //  [ValidateAntiForgeryToken]
    public ActionResult Delete(int id, Book book)
    {
        try
        {
            bookService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            return View();
        }
    }
}
