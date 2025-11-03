using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models.Catalogos
{
    [Table("tipoFactura_tipofacturas")]
    public class TipoFactura
    {
        [Key]
        public long id { get; set; }

        [Required]
        public string codigo { get; set; }
        public string descripcion { get; set; }
    }
}