using System.ComponentModel.DataAnnotations;

namespace LmsMvcApiAssignment2.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        public bool IsAvailable { get; set; }
    }
}
