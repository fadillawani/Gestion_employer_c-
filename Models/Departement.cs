using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Departement
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du département est obligatoire.")]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Le nom du département doit contenir entre 6 et 100 caractères.")]
        public string Name { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdateAt { get; set; }

        public bool IsArchived { get; set; } = false;

        // Relation One-to-Many
        public virtual ICollection<Employe> Employes { get; set; } = new List<Employe>();
    }
}
