using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models
{
    [Table("catalogos_categoria")]
    public class Categoria
    {
        [Key]
        public long id { get; set; }

        [Required]
        public string codigo { get; set; }

        [Required]
        public string descripcion {  get; set; }

        [JsonIgnore]
        public virtual ICollection<Productos> Productos { get; set; }

    }

}