using System;
using System.ComponentModel.DataAnnotations;

namespace RetroVideoGameStore.Models
{
    public class Category
    {
        [Required(ErrorMessage = "The ID field is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID must be greater than 0.")]
        public int ID { get; set; }

        [Required(ErrorMessage = "The Name field is required.")]
        public string Name { get; set; }
    }
}