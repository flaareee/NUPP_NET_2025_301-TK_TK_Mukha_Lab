using Library.Infrastructure.Data;

// Вставте це на самому початку методу Main
using (var context = new LibraryContext())
{
    // Ця команда автоматично створить файл .db, якщо його немає
    context.Database.EnsureCreated(); 
    Console.WriteLine("База даних успішно створена програмно!");
}