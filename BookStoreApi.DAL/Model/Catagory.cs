using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BookStoreApi.DAL.Model
{
    [Table("Categories")]
    [Index(nameof(CatagoryName), IsUnique = true)]
    public class Catagory
    {
        [Key]
        public Guid CatagoryId { get; set; }
        [Required, MaxLength(50)]
        public string CatagoryName { get; set; }
        [MaxLength(250)]
        public string? Description { get; set; }

    }
}
