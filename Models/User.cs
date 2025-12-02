using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace Models
{
    // Hérite d'IdentityUser pour avoir Email, PasswordHash, UserName, etc.
    public class User : IdentityUser
    {
        // Tu peux ajouter d'autres propriétés si nécessaire
        // Exemple : Roles personnalisés si tu ne veux pas utiliser RoleManager
        public List<string> CustomRoles { get; set; } = new List<string>();

        // Constructeur
        public User()
        {
        }
    }
}
