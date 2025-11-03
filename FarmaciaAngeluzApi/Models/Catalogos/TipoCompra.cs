using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace FarmaciaAngeluzApi.Models.Catalogos
{
    public class TipoCompra
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

    }
}