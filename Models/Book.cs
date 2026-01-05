using System.ComponentModel.DataAnnotations;

namespace Level_2___Intermediate_Integration.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        [StringLength(200, ErrorMessage = "Author name cannot exceed 200 characters")]
        public string Author { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        [StringLength(13, MinimumLength = 10, ErrorMessage = "ISBN must be between 10 and 13 characters")]
        public string ISBN { get; set; }

        [Required(ErrorMessage = "Publication year is required")]
        [Range(1800, 2024, ErrorMessage = "Publication year must be between 1800 and 2024")]
        public int PublicationYear { get; set; }

        [Required(ErrorMessage = "Genre is required")]
        [StringLength(100, ErrorMessage = "Genre cannot exceed 100 characters")]
        public string Genre { get; set; }
    }
}