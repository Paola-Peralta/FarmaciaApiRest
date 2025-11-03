using FarmaciaAngeluzApi.Models.Movimientos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models
{
    public class DetalleCompra
    {
        [Required]
        [ForeignKey("Compras")]
        public int ComprasId { get; set; }

        public virtual Compras Compras { get; set; }

        [Required]
        [ForeignKey("Productos")]
        public int ProductosId { get; set; }

        public virtual Productos Productos { get; set; }

        public int Cantidad { get; set; }
        public int Precio { get; set; }
    }
}