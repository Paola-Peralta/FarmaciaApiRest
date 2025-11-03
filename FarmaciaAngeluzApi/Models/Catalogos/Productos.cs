using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models
{
    public class Productos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CodigoProducto { get; set; }

        [Required]
        public string NombreProducto { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        public DateTime FechaVencimiento {  get; set; }

        public double Precio { get; set; }

        [ForeignKey("Categoria")]
        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; }

        [ForeignKey("UnidadMedida")]
        public int UnidadMedidadId { get; set; }
        public virtual UnidadMedida unidadMedida { get; set; }

        [ForeignKey("Presentacion")]
        public int PresentacionId { get; set; }
        public virtual Presentacion presentacion { get; set; }
    }
}