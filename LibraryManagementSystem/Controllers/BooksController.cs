using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly BookLibDbContext _ctx;
        public BooksController(BookLibDbContext ctx) => _ctx = ctx;

        public IActionResult Index(string? search)
        {
            var books = _ctx.Books
                .Where(b => search == null || b.Title.Contains(search))
                .ToList();

            return View(books);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Book book)
        {
            _ctx.Books.Add(book);
            _ctx.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var book = _ctx.Books.Find(id);
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(Book book)
        {
            _ctx.Books.Update(book);
            _ctx.SaveChanges();
            return RedirectToAction("Index");
        }

        // Delete
        public IActionResult Delete(int id)
        {
            var book = _ctx.Books.Find(id);
            return View(book);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var bookissues = _ctx.BookIssues.Where(bi => bi.BookId == id).ToList();
            _ctx.BookIssues.RemoveRange(bookissues);
            _ctx.SaveChanges();
            var book = _ctx.Books.Find(id);
            _ctx.Books.Remove(book);
            _ctx.SaveChanges();


            return RedirectToAction("Index");
        }

        // Issue
        public IActionResult Issue(int id)
        {
            var book = _ctx.Books.Find(id);
            book.IsIssued = true;

            _ctx.BookIssues.Add(new BookIssue
            {
                BookId = id,
                IssuedDate = DateTime.Now
            });

            _ctx.SaveChanges();
            return RedirectToAction("Index");
        }

        // Return
        public IActionResult Return(int id)
        {
            var book = _ctx.Books.Find(id);
            book.IsIssued = false;

            var issue = _ctx.BookIssues.First(i => i.BookId == id && i.ReturnedDate == null);
            issue.ReturnedDate = DateTime.Now;

            _ctx.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
