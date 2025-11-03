using FarmaciaAngeluzApi.Models.Catalogos;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Web;

namespace FarmaciaAngeluzApi.Models
{
    public class FarmaciaContext : DbContext
    {
        public FarmaciaContext() : base("name=FarmaciaConnection") { }

        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Presentacion> Presentacion { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            base.OnModelCreating(modelBuilder);
        }

        public System.Data.Entity.DbSet<FarmaciaAngeluzApi.Models.Proveedores> Proveedores { get; set; }

        public System.Data.Entity.DbSet<FarmaciaAngeluzApi.Models.Categoria> Categorias { get; set; }

        public System.Data.Entity.DbSet<FarmaciaAngeluzApi.Models.UnidadMedida> UnidadMedidas { get; set; }

        public System.Data.Entity.DbSet<FarmaciaAngeluzApi.Models.Departamento> Departamentoes { get; set; }

        public System.Data.Entity.DbSet<FarmaciaAngeluzApi.Models.Municipio> Municipios { get; set; }

        public System.Data.Entity.DbSet<FarmaciaAngeluzApi.Models.Catalogos.TipoCompra> TipoCompras { get; set; }

        public System.Data.Entity.DbSet<FarmaciaAngeluzApi.Models.Catalogos.TipoFactura> TipoFacturas { get; set; }

        public System.Data.Entity.DbSet<FarmaciaAngeluzApi.Models.Catalogos.Sucursal> Sucursals { get; set; }

        public System.Data.Entity.DbSet<FarmaciaAngeluzApi.Models.Productos> Productos { get; set; }
    }
}