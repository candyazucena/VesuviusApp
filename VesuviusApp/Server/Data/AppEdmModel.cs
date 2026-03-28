using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Server.Data
{
    public static class AppEdmModel
    {
        public static IEdmModel GetModel()
        {
            var builder = new ODataConventionModelBuilder();            
            var users = builder.EntitySet<Users>(nameof(Users));
            var roles = builder.EntitySet<Roles>(nameof(Roles));
            var session = builder.EntitySet<Session>(nameof(Session));
            var screen = builder.EntitySet<Screen>(nameof(Screen));
            var screenRoles = builder.EntitySet<ScreenRoles>(nameof(ScreenRoles));           
            var oc_detalle = builder.EntitySet<OC_Detalle>(nameof(OC_Detalle));
            var inv_prod_cajas = builder.EntitySet<Inv_Prod_Cajas>(nameof(Inv_Prod_Cajas));
            var ubi_mstr = builder.EntitySet<Ubi_Mstr>(nameof(Ubi_Mstr));
            var prod_mstr = builder.EntitySet<Prod_Mstr>(nameof(Prod_Mstr));
            var oc_cab = builder.EntitySet<OC_Cab>(nameof(OC_Cab));
            var lectura_QR = builder.EntitySet<Lectura_QR>(nameof(Lectura_QR));
            var pick_list = builder.EntitySet<Pick_List>(nameof(Pick_List));
            var pick_list_line = builder.EntitySet<Pick_List_Line>(nameof(Pick_List_Line));
            var inv_prod = builder.EntitySet<Inv_Prod>(nameof(Inv_Prod));
            var station = builder.EntitySet<Station>(nameof(Station));
            var putAwaitList = builder.EntitySet<PutAwaitList>(nameof(PutAwaitList));
            var transportes = builder.EntitySet<Transportes>(nameof(Transportes));
            var conteociclico = builder.EntitySet<ConteoCiclico>(nameof(ConteoCiclico));
            var tipoDeConteoCiclico = builder.EntitySet<TipoDeConteoCiclico>(nameof(TipoDeConteoCiclico));
            var detallesConteoCiclico = builder.EntitySet<DetallesConteoCiclico>(nameof(DetallesConteoCiclico));
            var estadosEnConteosCiclicos = builder.EntitySet<EstadosEnConteosCiclicos>(nameof(EstadosEnConteosCiclicos));
            var paquetesEnConteoCiclico = builder.EntitySet<PaquetesEnConteoCiclico>(nameof(PaquetesEnConteoCiclico));
            var Embarque = builder.EntitySet<embarque>(nameof(embarque)); 

            return builder.GetEdmModel();
        }
    }
}
