using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace FarmaciaAngeluzApi.Models.Catalogos
{
    [Table("tipoCompra_tipocompras")]
    public class TipoCompra
    {
        [Key]
        public long id { get; set; }

        [Required]
        public string codigo { get; set; }
        public string descripcion { get; set; }

    }
}