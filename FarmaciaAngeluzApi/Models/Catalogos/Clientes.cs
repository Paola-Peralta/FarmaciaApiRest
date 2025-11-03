using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models
{
    [Table("clientes_clientes")]
    public class Clientes
    {
        [Key]
        public long id { get; set; }

        [Required]
        public string codigo { get; set; }

        [Required]
        public string nombres { get; set; }

        [Required]
        public string primerApellido { get; set; }

        public string segundoApellido { get; set; }

        public string direccion { get; set; }

        public string telefono { get; set;}

    }
}