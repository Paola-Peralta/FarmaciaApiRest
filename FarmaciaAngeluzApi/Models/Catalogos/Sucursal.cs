using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models.Catalogos
{
    [Table("catalogos_sucursal")]
    public class Sucursal
    {
        [Key]
        public long id { get; set; }

        [Required]
        public string codigo { get; set; }

        [Required]
        public string nombre { get; set; }

        [ForeignKey("Municipio")]
        public long municipio_id { get; set; }

        [JsonIgnore]
        public virtual Municipio Municipio { get; set; }
    }
}