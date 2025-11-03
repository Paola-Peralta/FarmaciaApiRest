using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models.Catalogos
{
    public class TipoFactura
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }
}