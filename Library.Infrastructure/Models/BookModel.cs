using System.ComponentModel.DataAnnotations;

namespace Library.Infrastructure.Models
{
    public class BookModel
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Title { get; set; }
        
        public Guid ExternalId { get; set; } // Для синхронізації з Guid з ЛР2

        // Зв'язок один-до-багатьох (Many Books to One Author)
        public int AuthorId { get; set; }
        public AuthorModel Author { get; set; }
    }

    public class AuthorModel
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        
        // Навігаційна властивість
        public List<BookModel> Books { get; set; } = new List<BookModel>();
    }
}