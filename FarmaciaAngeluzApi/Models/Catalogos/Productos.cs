using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models
{
    [Table("productos_producto")]
    public class Productos
    {
        [Key]
        public long id { get; set; }

        [Required]
        public string codigoProducto { get; set; }

        [Required]
        public string nombreProducto { get; set; }

        [Required]
        public int cantidad { get; set; }

        [Required]
        public DateTime fechaVencimiento {  get; set; }

        public double precio { get; set; }

        /// Categoria

        [ForeignKey("Categoria")]
        public long categoria_id { get; set; }

        [JsonIgnore]
        public virtual Categoria Categoria { get; set; }

        ///Unidad Medida

        [ForeignKey("UnidadMedida")]
        public long medidas_id { get; set; }

        [JsonIgnore]
        public virtual UnidadMedida UnidadMedida { get; set; }

        //Presentacion

        [ForeignKey("Presentacion")]
        public long presentaciones_id { get; set; }

        [JsonIgnore]
        public virtual Presentacion Presentacion { get; set; }
    }
}