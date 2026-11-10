using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace GamingAdmin.Models
{
    [Authorize(Roles="gamer")]
    public class GamerReview
    {
        // primary key
        public int Id { get; set; }

        // foreign key
        public int GameId { get; set; }

        [ValidateNever]
        [ScaffoldColumn(false)]
        public Game Game { get; set; } = null!;

        [Required]
        public string Genre { get; set; } = string.Empty;

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; } // 1-5 stars

        [Required]
        public bool IsPublished { get; set; } = false;

        public string CreatedBy { get; set; } = string.Empty;

        [ScaffoldColumn(false)]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
}
