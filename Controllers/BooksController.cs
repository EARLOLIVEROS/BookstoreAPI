using Microsoft.AspNetCore.Mvc;
using BookstoreAPI.Models;

namespace BookstoreAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        // Temporary in-memory data (later si Rommel mag-a-add ng real DB)
        private static List<Book> books = new List<Book>
        {
            new Book { Id=1, Title="Dune", Author="Frank Herbert", Genre="Fiction", ISBN="978-0-441-01359-0", Price=599, Stock=10, Description="..." },
            new Book { Id=2, Title="Game of Thrones", Author="George R.R. Martin", Genre="Fiction", ISBN="978-0-553-10354-0", Price=699, Stock=8, Description="..." },
            new Book { Id=3, Title="The Chronicles of Narnia", Author="C.S. Lewis", Genre="Fiction", ISBN="978-0-06-176490-5", Price=499, Stock=15, Description="..." },
            new Book { Id=4, Title="Percy Jackson", Author="Rick Riordan", Genre="Fiction", ISBN="978-0-7868-3865-8", Price=449, Stock=12, Description="..." },
            new Book { Id=5, Title="The Name of the Wind", Author="Patrick Rothfuss", Genre="Fiction", ISBN="978-0-7564-0407-1", Price=649, Stock=7, Description="..." },
            new Book { Id=6, Title="The Woman in the Window", Author="A.J Finn", Genre="Non-Fiction", ISBN="978-0-618-00221-3", Price=549, Stock=20, Description="..." },
            new Book { Id=7, Title="The Silence of the Lambs", Author="Thomas Harris", Genre="Non-Fiction", ISBN="978-0-399-59050-4", Price=599, Stock=5, Description="..." },
            new Book { Id=8, Title="The Girl with the Dragon Tattoo", Author="Stieg Larsson", Genre="Non-Fiction", ISBN="978-0-307-45454-6", Price=499, Stock=9, Description="..." },
            new Book { Id=9, Title="Gone Girl", Author="Gillian Flynn", Genre="Non-Fiction", ISBN="978-0-307-58836-4", Price=449, Stock=11, Description="..." },
            new Book { Id=10, Title="The Da Vinci Code", Author="Dan Brown", Genre="Non-Fiction", ISBN="978-0-385-50420-8", Price=599, Stock=14, Description="..." },
            new Book { Id=11, Title="Murder of the Orient Express", Author="Paulo Coelho", Genre="Non-Fiction", ISBN="978-0-06-112241-5", Price=399, Stock=18, Description="..." },

        };
        private static int nextId = 6;

        // ✅ ENDPOINT 1: GET all books
        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetAll()
        {
            return Ok(books);
        }

        // ✅ ENDPOINT 2: GET single book by id
        [HttpGet("{id}")]
        public ActionResult<Book> GetById(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound(new { message = "Book not found." });
            return Ok(book);
        }

        // ✅ ENDPOINT 3: POST - Add new book
        [HttpPost]
        public ActionResult<Book> Create([FromBody] Book book)
        {
            // Business Rule 1: Price must be between 1 and 50000
            if (book.Price < 1 || book.Price > 50000)
                return BadRequest(new { message = "Price must be between ₱1 and ₱50,000." });

            // Business Rule 2: Stock cannot be negative
            if (book.Stock < 0)
                return BadRequest(new { message = "Stock cannot be negative." });

            // Business Rule 3: ISBN must be unique
            if (books.Any(b => b.ISBN == book.ISBN))
                return BadRequest(new { message = "ISBN already exists. Must be unique." });

            // Validation
            if (string.IsNullOrWhiteSpace(book.Title))
                return BadRequest(new { message = "Title is required." });
            if (string.IsNullOrWhiteSpace(book.Author))
                return BadRequest(new { message = "Author is required." });
            if (string.IsNullOrWhiteSpace(book.ISBN))
                return BadRequest(new { message = "ISBN is required." });

            book.Id = nextId++;
            books.Add(book);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        // ✅ ENDPOINT 4: PUT - Update book
        [HttpPut("{id}")]
        public ActionResult<Book> Update(int id, [FromBody] Book updated)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound(new { message = "Book not found." });

            // Business Rules
            if (updated.Price < 1 || updated.Price > 50000)
                return BadRequest(new { message = "Price must be between ₱1 and ₱50,000." });
            if (updated.Stock < 0)
                return BadRequest(new { message = "Stock cannot be negative." });
            if (books.Any(b => b.ISBN == updated.ISBN && b.Id != id))
                return BadRequest(new { message = "ISBN already exists." });

            book.Title = updated.Title;
            book.Author = updated.Author;
            book.Genre = updated.Genre;
            book.ISBN = updated.ISBN;
            book.Price = updated.Price;
            book.Stock = updated.Stock;
            book.Description = updated.Description;

            return Ok(book);
        }

        // ✅ ENDPOINT 5: DELETE - Remove book
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound(new { message = "Book not found." });
            books.Remove(book);
            return Ok(new { message = $"'{book.Title}' deleted successfully." });
        }
    }
}