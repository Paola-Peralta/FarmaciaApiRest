using FarmaciaAngeluzApi.Models.Catalogos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models
{
    [Table("catalogos_municipio")]
    public class Municipio
    {
        [Key]
        public long id { get; set; }

        [Required]
        public string codigo { get; set; }

        [Required]
        public string descripcion { get; set; }



        [ForeignKey("Departamento")]
        public long departamento_id { get; set; }
        [JsonIgnore]
        public virtual Departamento Departamento { get; set; }

        [JsonIgnore]
        public virtual ICollection<Sucursal> Sucursal { get; set; }
    }
}