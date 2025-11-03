using FarmaciaAngeluzApi.Models.Catalogos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models.Movimientos
{
    public class Factura
    {
        [Key]
        public int Id { get; set; }
        public string Codigo { get; set; }

        public DateTime Fecha { get; set; }

        [Required]
        [ForeignKey("Clientes")]
        public int ClientesId { get; set; }
        public virtual Clientes Clientes { get; set; }

        [Required]
        [ForeignKey("TipoFactura")]
        public int FacturaId { get; set; }

        public virtual TipoFactura TipoFactura { get; set; }

        [Required]
        [ForeignKey("Sucursal")]
        public int SucursalId { get; set; }
        public virtual Sucursal Sucursal { get; set; }

    }

    public class DetalleFactura
    {
        [Required]
        [ForeignKey("Factura")]
        public int FacturaId { get; set; }
        public virtual Factura Factura { get; set; }

        [Required]
        [ForeignKey("Productos")]
        public int ProductosId { get; set; }
        public virtual Productos Productos { get; set; }

        public int Cantidad { get; set; }

        public int Precio {  get; set; }

        public int Iva {  get; set; }
        public  int Descuento { get; set; }

    }
}