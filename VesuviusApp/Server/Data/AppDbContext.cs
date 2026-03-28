using EntityFramework.Exceptions.Sqlite;
using IdentityServer4.EntityFramework.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VesuviusApp.Server.Extensions;
using VesuviusApp.Shared.Models;
using VesuviusApp.Server.Controllers;

namespace VesuviusApp.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions options,
            IOptions<OperationalStoreOptions> operationalStoreOptions) : base(options)
        {
        }

        public virtual DbSet<LabelMatrix> LabelMatrix { get; set; }       
        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<Roles> Roles { get; set; }
        public virtual DbSet<Session> Session { get; set; }
        public virtual DbSet<Screen> Screen { get; set; }
        public virtual DbSet<ScreenRoles> ScreenRoles { get; set; }
        public virtual DbSet<OC_Detalle> OC_Detalle { get; set; }
        public virtual DbSet<Inv_Prod_Cajas> Inv_Prod_Cajas { get; set; }
        public virtual DbSet<Ubi_Mstr> Ubi_Mstr { get; set; }
        public virtual DbSet<Prod_Mstr> Prod_Mstr { get; set; }
        public virtual DbSet<Error> Error { get; set; }
        public virtual DbSet<ErrorCC> ErrorCC { get; set; }
        public virtual DbSet<ErrorInserta> ErrorInserta { get; set; }
        public virtual DbSet<PutAwaitList> PutAwaitList { get; set; }
        public virtual DbSet<CreaPutAwait> CreaPutAwait { get; set; }
        public virtual DbSet<ErrorSecuencia> ErrorSecuencia { get; set; }
        public virtual DbSet<ProdDesc> ProdDesc { get; set; }
        public virtual DbSet<CompUbicacion> CompUbicacion { get; set; }
        public virtual DbSet<Cons_Inv_Prod_Cajas> Cons_Inv_Prod_Cajas { get; set; }
        public virtual DbSet<TotUbi> TotUbi { get; set; }
        public virtual DbSet<ValUbi> ValUbi { get; set; }
        public virtual DbSet<OC_Cab> OC_Cab { get; set; }
        public virtual DbSet<OC_CabUsuario> OC_CabUsuario { get; set; }
        public virtual DbSet<NumOC_Cab> NumOC_Cab { get; set; }
        public virtual DbSet<ValCantLinea> ValCantLinea { get; set; }
        public virtual DbSet<Lectura_QR> Lectura_QR { get; set; }
        public virtual DbSet<CajaPallet> CajaPallet { get; set; }
        public virtual DbSet<CierraOrden> CierraOrden { get; set; }
        public virtual DbSet<CuentaCajas> CuentaCajas { get; set; }
        public virtual DbSet<CierraOrdenCompleta> CierraOrdenCompleta { get; set; }
        public virtual DbSet<Pick_List> Pick_List { get; set; }
        public virtual DbSet<Pick_List_Line> Pick_List_Line { get; set; }
        public virtual DbSet<Inv_Prod> Inv_Prod { get; set; }
        public virtual DbSet<BuscaLote2> BuscaLote2 { get; set; }
        public virtual DbSet<BuscaLoteProv> BuscaLoteProv { get; set; }
        public virtual DbSet<ErrorPL> ErrorPL { get; set; }
        public virtual DbSet<ErrorPL3> ErrorPL3 { get; set; }
        public virtual DbSet<Pick_List_Num> Pick_List_Num { get; set; }
        public virtual DbSet<Station> Station { get; set; }
        public virtual DbSet<InvProdCajasXUbi> InvProdCajasXUbi { get; set; }
        public virtual DbSet<CambiaUbiXCaja> CambiaUbiXCaja { get; set; }
        public virtual DbSet<Llave> Llave { get; set; }
        public virtual DbSet<Transportes> Transportes { get; set; }
        
        public virtual DbSet<embarque> embarque { get; set; }
        public virtual DbSet<ConteoCiclico> ConteoCiclico { get; set; }
        public virtual DbSet<TipoDeConteoCiclico> TipoDeConteoCiclico { get; set; }
        public virtual DbSet<DetallesConteoCiclico> DetallesConteoCiclico { get; set; }
        public virtual DbSet<EstadosEnConteosCiclicos> EstadosEnConteosCiclicos { get; set; }
        public virtual DbSet<PaquetesEnConteoCiclico> PaquetesEnConteoCiclico { get; set; }
        public virtual DbSet<ConteoPaquete> ConteoPaquete { get; set; }
        public virtual DbSet<TareaCC> TareaCC { get; set; }
        public virtual DbSet<ValidaConteoCiclico> ValidaConteoCiclico { get; set; }
        public virtual DbSet<NumEmbarque> NumEmbarque { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableSensitiveDataLogging();
            optionsBuilder.UseExceptionProcessor();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.SetDefaultValues();

            //Se agregan las llaves primarias y foraneas que son multiples o compuestas
            modelBuilder.Entity<OC_Detalle>().HasKey(u => new
            {
                u.OC_Num,
                u.Producto
            });

            modelBuilder.Entity<Pick_List_Line>().HasKey(u => new
            {
                u.PL_Num,
                u.PL_Linea_Num
            });

            modelBuilder.Entity<Ubi_Mstr>().HasKey(u => new
            {
                u.Ubi                
            });

            //Se agrega para indicar que no es una tabla y no cuenta con llaves primarias ni foraneas
            modelBuilder.Entity<Error>().HasNoKey();
            modelBuilder.Entity<ErrorCC>().HasNoKey();
            modelBuilder.Entity<ErrorPL>().HasNoKey();
            modelBuilder.Entity<ErrorPL3>().HasNoKey();
            modelBuilder.Entity<ErrorSecuencia>().HasNoKey();
            modelBuilder.Entity<ErrorInserta>().HasNoKey();
            modelBuilder.Entity<ProdDesc>().HasNoKey();
            modelBuilder.Entity<Cons_Inv_Prod_Cajas>().HasNoKey();
            modelBuilder.Entity<TotUbi>().HasNoKey();
            modelBuilder.Entity<ValUbi>().HasNoKey();
            modelBuilder.Entity<OC_CabUsuario>().HasNoKey();
            modelBuilder.Entity<NumOC_Cab>().HasNoKey();
            modelBuilder.Entity<ValCantLinea>().HasNoKey();
            modelBuilder.Entity<CajaPallet>().HasNoKey();
            modelBuilder.Entity<CierraOrden>().HasNoKey();
            modelBuilder.Entity<CuentaCajas>().HasNoKey();
            modelBuilder.Entity<CierraOrdenCompleta>().HasNoKey();
            modelBuilder.Entity<BuscaLote2>().HasNoKey(); 
            modelBuilder.Entity<BuscaLoteProv>().HasNoKey();            
            modelBuilder.Entity<Pick_List_Num>().HasNoKey();
            modelBuilder.Entity<InvProdCajasXUbi>().HasNoKey();
            modelBuilder.Entity<CreaPutAwait>().HasNoKey();
            modelBuilder.Entity<CambiaUbiXCaja>().HasNoKey();
            modelBuilder.Entity<Llave>().HasNoKey();
            modelBuilder.Entity<NumEmbarque>().HasNoKey();
            modelBuilder.Entity<ConteoPaquete>().HasNoKey();
            modelBuilder.Entity<TareaCC>().HasNoKey();
            modelBuilder.Entity<ValidaConteoCiclico>().HasNoKey(); 
        }
    }   
}