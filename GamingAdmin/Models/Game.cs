using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace GamingAdmin.Models
{
    public class Game
    {
        // Id
        public int Id { get; set; }

        // GenreId & Genre, commented out the old Genre
        public int GenreId { get; set; }

        [ValidateNever]
        public Genre Genre { get; set; } = null!;

        // This is my version of AudienceRating, commented out Rating
        public int GamerRatingId { get; set; }

        [ValidateNever]
        public GamerRating GamerRating { get; set; } = null!;

        // navigation property - a game has many gamer reviews
        [ValidateNever]
        [ScaffoldColumn(false)]
        public List<GamerReview> GamerReviews { get; set; } = new List<GamerReview>();

        // Data Annotations for validation and display purposes
        [Required(ErrorMessage = "Title is required")]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Synopsis is required")]
        [Display(Name = "Synopsis")]
        public string Synopsis { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Genre is required")]
        //[Display(Name = "Genre")]
        //public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Platform is required")]
        [Display(Name = "Platform")]
        public string Platform { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Rating is required")]
        //[Display(Name = "Rating")]
        //public string Rating { get; set; } = string.Empty;

        [Required(ErrorMessage = "Achievements are required")]
        [Display(Name = "Achievements")]
        public string Achievements { get; set; } = string.Empty;

        [Required(ErrorMessage = "Release Date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:MMMM d, yyyy}")]
        [Range(typeof(DateTime), "1970-01-01", "2100-12-31",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Enter a valid release date")]
        public DateTime ReleaseDate { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 1000.00, ErrorMessage = "Price must be between $0.01 and $1000.00")]
        public decimal Price { get; set; }

        //[NotMapped]
        //public IFormFile? ImageFile { get; set; }

        [ValidateNever]
        public string ImageUrl { get; set; } = string.Empty;

    } // End of class Game
} // End of namespace GamingAdmin.Models
