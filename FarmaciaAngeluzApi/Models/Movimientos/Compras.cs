using FarmaciaAngeluzApi.Models.Catalogos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models.Movimientos
{
    public class Compras
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Codigo { get; set; }

        [Required]
        [ForeignKey("Proveedores")]
        public int ProveedorId { get; set; }
        public virtual Proveedores Proveedores { get; set; }

        [Required]
        [ForeignKey("TipoCompra")]
        public int TipoCompraId { get; set; }
        public virtual TipoCompra TipoCompra { get; set; }


        [Required]
        [ForeignKey("Sucursal")]
        public int SucursalId { get; set; }
        public virtual Sucursal Scursal { get;  set; }

    }

    public class DetalleCompra
    {
        [Required]
        [ForeignKey("Compras")]
        public int ComprasId { get; set; }

        public virtual Compras Compras { get; set; }

        [Required]
        [ForeignKey("Productos")]
        public int  ProductosId {  get; set; }

        public virtual Productos Productos { get; set; }    

        public int Cantidad { get; set; }
        public int Precio {  get; set; }
    }
}