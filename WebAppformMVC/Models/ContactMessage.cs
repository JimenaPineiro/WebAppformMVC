using System.ComponentModel.DataAnnotations;

namespace WebAppformMVC.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El Nombre es obligatorio")]

        public string Nombre { get; set; }

        [Required(ErrorMessage = "El Correo electronico es obligatorio")]
        [EmailAddress(ErrorMessage = "El Correo electronico no es valido")]

        public string Correo { get; set; }
        [Required(ErrorMessage = "El Mensaje es obligatorio")]
        [StringLength(500, ErrorMessage = "El mensaje no puede superar los 500 caracteres")]

        public string Mensaje { get; set; }

    }
}
