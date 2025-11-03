using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models
{
    public class Proveedores
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public string codigo { get; set; }

        [Required]
        public string nombres { get; set; }

        [Required]
        public string primerApellido { get; set; }

        public string segundoApellido { get; set; }

        [Required]
        public string email { get; set; }

        public string direccion { get; set; }

        public string telefono { get; set; }
    }
}