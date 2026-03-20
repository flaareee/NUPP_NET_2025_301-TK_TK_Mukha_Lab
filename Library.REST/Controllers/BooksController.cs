using Microsoft.AspNetCore.Mvc;
// Додайте using вашого простору імен з ЛР3

[ApiController]
[Route("api/[controller]")] 
public class BooksController : ControllerBase
{
    private readonly ICrudServiceAsync<BookModel> _service;

    public BooksController(ICrudServiceAsync<BookModel> service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.ReadAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BookModel model)
    {
        var result = await _service.CreateAsync(model);
        return result ? CreatedAtAction(nameof(GetAll), model) : BadRequest();
    }
}