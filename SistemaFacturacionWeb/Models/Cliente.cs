using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SistemaFacturacionWeb.Models
{
    [Index(nameof(Email),IsUnique =true)]
    [Index(nameof(Cedula), IsUnique = true)]
    public class Cliente
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string Dirección { get; set; }
        public string Email { get; set; }
       
    }
}
