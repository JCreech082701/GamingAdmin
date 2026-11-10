using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace GamingAdmin.Models
{
    public class GamerReview
    {
        // primary key
        public int Id { get; set; }

        // foreign key
        [Display(Name = "Game")]
        public int GameId { get; set; }

        // navigation property
        [ValidateNever]
        [ScaffoldColumn(false)]
        public Game Game { get; set; } = null!;



        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(1, 5)]
        [Display(Name = "Rating (1-5)")]
        public int Rating { get; set; } // 1-5 stars

        [Required]
        [Display(Name = "Published")]
        public bool IsPublished { get; set; } = false;

        [Display(Name = "Created By")]
        public string CreatedBy { get; set; } = string.Empty;

        [ScaffoldColumn(false)]
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; }
    }
}
