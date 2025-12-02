using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Models
{
    [Index(nameof(Telephone), IsUnique = true)]
    public class Employe : User
    {
        [Required(ErrorMessage = "Le nom de l’employé est obligatoire.")]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Le nom de l’employé doit contenir entre 6 et 100 caractères.")]
        public string NomComplet { get; set; }

        [Required(ErrorMessage = "Le numéro de téléphone est obligatoire.")]
        [RegularExpression(@"^(77|78)[0-9]{7}$",
            ErrorMessage = "Le numéro de téléphone doit commencer par 77 ou 78 et contenir 9 chiffres.")]
        [StringLength(25)]
        public string Telephone { get; set; }

        public string Adresse { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdateAt { get; set; }

        [Required]
        public int DepartementId { get; set; }

        public virtual Departement Departement { get; set; }

        public bool IsArchived { get; set; } = false;

        [Required]
        [StringLength(100)]
        public string NumEmp { get; set; }

        /// <summary>
        /// Chemin vers l’image stockée (dans DB)
        /// </summary>
       /* [StringLength(255)]
       public string Photo { get; set; }

        /// <summary>
        /// Image uploadée en mémoire (non mappée DB)
        /// </summary>
       [NotMapped]
        public IFormFile PhotoFile { get; set; }*/
    }
}
