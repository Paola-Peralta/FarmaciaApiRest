using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models
{
    public class Estado
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Codigo { get; set; }

        public string TipoEstado { get; set; }
    }
}