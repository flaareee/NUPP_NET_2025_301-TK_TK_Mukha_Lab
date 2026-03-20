[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    [HttpGet]
    [cite_start][AllowAnonymous] // Перегляд книг доступний усім [cite: 172, 188]
    public async Task<IActionResult> GetAll() { /* ... */ }

    [HttpPost]
    [cite_start][Authorize(Roles = "Admin, Librarian")] // Тільки персонал може додавати книги 
    public async Task<IActionResult> Create([FromBody] BookModel model) { /* ... */ }

    [HttpDelete("{id}")]
    [cite_start][Authorize(Roles = "Admin")] // Тільки адмін може видаляти [cite: 189]
    public async Task<IActionResult> Delete(int id) { /* ... */ }
}