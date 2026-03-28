using MatBlazor;
using VesuviusApp.Client.Clases;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using VesuviusApp.Client.Services;
using VesuviusApp.Shared.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace VesuviusApp.Client.Pages.Operations
{
    //pagina de ayuda https://mudblazor.com/components/dialog#api

    public partial class Embarques
    {
        [Inject] HttpClient HttpClient { get; set; }
        [Inject] ApiSession ApiSession { get; set; }

        clsFormat objFormat = new clsFormat();

        public string PL1 = "", PL = "", LotSerial = "", Trans="", Trans1 = "", Emb= "", Emb1 = "", NumEmb = "", CajaEmb ="", CajaPL= "", CajaTrans ="";
        public int Cantidad = 0;
        short nErrorInv = 0;
        string nErrorMsg = "";
        string key;
        //string? NumEmbarque ="";
        string NumEmbarque = "";

        public string producto = "", Lote = "", orden = "", FechaEmbarque = "", cajas = "", cliente = "", LoteProv = "", descripcion = "";       
        public string pallet = "", Secuencia = "", Attributo1 = "", ErrorMsg = "", RowID = "";
        public string ubicacion = "";
        public short ErrorNum = 0;
        bool showView = true;       
        
        private string _currentSelectedTask;
        

        public bool IsLoading { get; set; }        
        public List<Transportes> TransportesList = new List<Transportes>(); 

        string usuario = "";
        Guid usuarioRowID = Guid.Empty;

        protected override async Task OnInitializedAsync()
        {
            var result = await ApiSession.GetUser();
            usuario = result.Value.UserName;
            usuarioRowID = result.Value.Id;

            await ConsultaEmbarque(120, usuario);
            await PLPendiente(result.Value.UserName);
            await ConsultaTrans();           
        }

        bool dialogIsOpenPallet = false; //Dialogo Valida Pallet
        bool dialogIsOpenPallet1 = false; //Dialogo Valida Pallet
        bool dialogIsOpenPallet2 = false; //Dialogo Valida creacion de putawait con tarimas no embarcadas
        bool dialogIsOpenPL = false; //Dialogo de Valida PickList
        bool dialogIsOpenTrans = false; //Dialogo de Valida Transporte
        bool dialogIsOpenCierraPL = false; //Dialogo Valida Cierra PL


        public async Task<List<Error>> CreaNumEmbarque()
        {
            string NumEmb = "", Consecutivo = "", FechaSerial = "";

            DateTime Fecha = DateTime.Today;
            string Fecha1 = objFormat.FormatFecha8Digitos(Fecha);

            var response = await HttpClient.GetFromJsonAsync<List<NumEmbarque>>($"CreaNumEmbarque/Embarque_CAB/{121}/{Fecha1}");
            NumEmbarqueList = response.ToList();

            if (NumEmbarqueList.Count.Equals(0))
            {
                NumEmb = "EMB" + Convert.ToString(Fecha1) + "00";
            }
            else
            {                
                NumEmb = NumEmbarqueList.Max(x => x.NUM_EMBARQUE);
                FechaSerial = NumEmb.Substring(0, 8);
                if (FechaSerial == Fecha1)
                {
                    Consecutivo = Convert.ToString(Convert.ToInt32(NumEmb.Substring(11, 2)) + 1);
                    //Consecutivo = ((Convert.ToString(Consecutivo).Length == 1) ? "00" + Convert.ToString(Consecutivo) : (Convert.ToString(Consecutivo).Length == 2) ? "0" + Convert.ToString(Consecutivo) : Convert.ToString(Consecutivo));
                    Consecutivo = ((Convert.ToString(Consecutivo).Length == 1) ? "0" + Convert.ToString(Consecutivo) : Convert.ToString(Consecutivo));
                    NumEmb = "EMB" + Convert.ToString(Fecha1) + Consecutivo;
                }
            
            }
            NumEmbarque = NumEmb;
            return ErrorList;
        }
        public async Task ReversaPutAwait(string PL)
        {
            if (!(string.IsNullOrEmpty(PL.Trim())))
            {
                PL1= PL;
                await ConsultaReversa(PL, usuario, "Ubicacion", "PILI");

                if (!(string.IsNullOrEmpty(Trans1.Trim())))
                {
                    await ConsultaEmbarcado(119, PL1, Trans1);
                }
                StateHasChanged();
            }
            else
            {
                nErrorMsg = " Favor de seleccionar una PickList";
                OpenDialogPL();
            }
            StateHasChanged();
        }

        public async Task Almacena(string Trans)
        {
            Trans1 = Trans;
            if (!(string.IsNullOrEmpty(PL1)))
            {
                await ConsultaEmbarcado(119, PL1, Trans1);
                await ConsultaReversa(PL1, usuario, "Ubicacion", "PILI");
                StateHasChanged();
            }
            StateHasChanged();
        }
        
        public async Task<List<Transportes>> ConsultaTrans()
        {
            //StoreProcedure sp_Consultas, parametros: opcion 118
            var response = await HttpClient.GetFromJsonAsync<List<Transportes>>($"BuscarTransportes/Transportes/{118}");
            TransportesList = response.ToList();
            Console.WriteLine("La lista tiene " + TransportesList.Count());
            return TransportesList;
        }
        public async Task<List<Cons_Inv_Prod_Cajas>> ConsultaReversa(string PL, string usuario, string ubicacion, string TipoOrden)
        {
            //StoreProcedure sp_Consultas, parametros: opcion 27. Obtiene las cajas que han sido surtidas en las Lineas de PL, listas para se Embarcadas
            var response = await HttpClient.GetFromJsonAsync<List<Cons_Inv_Prod_Cajas>>($"CajasInventario/Inv_Prod_Cajas/{27}/{PL}/{usuario}/{ubicacion}/{TipoOrden}");
            InvProdCajas = response.ToList();
            Console.WriteLine("La lista tiene " + InvProdCajas.Count());
            return InvProdCajas;
        }

        public async Task<List<NumEmbarque>> ConsultaEmbarque(int opcion, string usuario)
        {                        
            var response = await HttpClient.GetFromJsonAsync<List<NumEmbarque>>($"ConsultaEmbarque/Embarque_CAB/{opcion}/{usuario}");
            NumEmbarqueList = response.ToList();
            Console.WriteLine("La lista tiene " + NumEmbarqueList.Count());

            foreach (var index in NumEmbarqueList)
            {
                NumEmbarque= Convert.ToString(index.NUM_EMBARQUE);
            }

            if (string.IsNullOrEmpty(NumEmbarque.Trim()))
            {
                await CreaNumEmbarque();
            }
            
            StateHasChanged();

            return NumEmbarqueList;
        }

        public async Task<List<Error>> CreaCabeceroEmbarque(int opcion, string NumEmbarque, string usuario)
        {
            var response = await HttpClient.GetFromJsonAsync<List<Error>>($"CreaCabeceroEmbarque/Embarque_CAB/{opcion}/{NumEmbarque}/{usuario}");
            ErrorList = response.ToList();
            Console.WriteLine("La lista tiene " + ErrorList.Count());

            foreach (var index in ErrorList)
            {
                nErrorInv = index.ERROR_NUMBER;
                nErrorMsg = index.ERROR_MESSAGE;
            }            
            StateHasChanged();

            return ErrorList;
        }
        void SortDataReversa(MatSortChangedEvent sort)
        {
            InvProdCajas = InvProdCajas.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<VesuviusApp.Shared.Models.Cons_Inv_Prod_Cajas>
                    comparison = null;
                switch (sort.SortId)
                {
                    case "Lote_Prov":
                        comparison = (s1, s2) => s1.Lote_Prov.CompareTo(s2.Lote_Prov);
                        break;
                    case "Producto":
                        comparison = (s1, s2) => s1.Producto.CompareTo(s2.Producto);
                        break;
                }
                if (comparison != null)
                {
                    if (sort.Direction == MatSortDirection.Desc)
                    {
                        InvProdCajas.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        InvProdCajas.Sort(comparison);
                    }
                }
            }
        }
        
        void SortDataNoEmbarcar(MatSortChangedEvent sort)
        {
            LlaveList = LlaveList.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<VesuviusApp.Shared.Models.Inv_Prod_Cajas>
                    comparison = null;
                switch (sort.SortId)
                {
                    case "Lote_Prov":
                        comparison = (s1, s2) => s1.Lote_Prov.CompareTo(s2.Lote_Prov);
                        break;
                    case "Producto":
                        comparison = (s1, s2) => s1.Producto.CompareTo(s2.Producto);
                        break;
                }
                if (comparison != null)
                {
                    if (sort.Direction == MatSortDirection.Desc)
                    {
                        LlaveList.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        LlaveList.Sort(comparison);
                    }
                }
            }
        }
        //public void SelectionReversa(object row)
        public async Task SelectionReversa(object row)
        {
            LotSerial = "";
            if (row == null)
            {
                _currentSelectedTask = "";
            }
            else
            {
                LotSerial = $"{((Cons_Inv_Prod_Cajas)row).Lote_Prov}";
                Cantidad = Convert.ToInt32($"{((Cons_Inv_Prod_Cajas)row).Cantidad}");
            }
            await CloseDialogPLReversa(Trans1, PL1);
        }

        //public void SelectionNoEmbarcar(object row)
        public async Task SelectionNoEmbarcar(object row)
        {
            LotSerial = "";
            if (row == null)
            {
                _currentSelectedTask = "";
            }
            else
            {
                LotSerial = $"{((Inv_Prod_Cajas)row).Lote_Prov}";
                Cantidad = Convert.ToInt32($"{((Inv_Prod_Cajas)row).Cantidad}");
            }
            await CloseDialogNoEmbarcar(Trans1, PL1);
        }

        public void OpenDialogPL()
        {
            dialogIsOpenPL = true;
        }
        public void CloseDialogPL()
        {
            dialogIsOpenPL = false;
        }
   
        public void CloseDialogTrans()
        {
            dialogIsOpenTrans = false;
        }

        public async Task CloseDialogPLReversa(string Trans1, string PL1)
        {
            if (!(string.IsNullOrEmpty(Trans1.Trim())))
            { 
                if (!(string.IsNullOrEmpty(PL1.Trim())))
                {
                    if (!(string.IsNullOrEmpty(LotSerial.Trim())))
                    {
                        await ConsultaEmbarque(120, usuario);
                        if (!(string.IsNullOrEmpty(NumEmbarque)))
                        {
                            await CreaCabeceroEmbarque(1, NumEmbarque, usuario);
                            if (nErrorInv.Equals(0))
                            {
                                await Embarcado(1, NumEmbarque, LotSerial, Cantidad, Trans1, usuario);
                                if (nErrorInv.Equals(0))
                                {
                                    await ConsultaEmbarcado(119, PL1, Trans1);
                                    await ConsultaReversa(PL1, usuario, "Ubicacion", "PILI");
                                    StateHasChanged();
                                }
                                else
                                {
                                    nErrorMsg = "No fue posible embarque la Tarima.";
                                    OpenDialogPL();
                                }
                            }
                        }
                        else
                        {
                            nErrorMsg = "No fue posible crear el Num de Embarque.";
                            OpenDialogPL();
                        }
                    }
                    else
                    {
                        nErrorMsg = "Seleccione una Tarima.";
                        OpenDialogPL();
                    }
                }
                else
                {
                    nErrorMsg = "Seleccione un PL.";
                    OpenDialogPL();
                }
            }
            else 
            {                
                nErrorMsg = "Seleccione un Transportista.";
                OpenDialogPL();
            }
        }

        public async Task CloseDialogNoEmbarcar(string Trans1, string PL1)
        {
            if (!(string.IsNullOrEmpty(Trans1.Trim())))
            {
                if (!(string.IsNullOrEmpty(PL1.Trim())))
                {
                    await ConsultaEmbarque(120, usuario);

                    await Embarcado(2, NumEmbarque, LotSerial, Cantidad, Trans1, usuario);
                    if (nErrorInv.Equals(0))
                    {
                        await ConsultaEmbarcado(119, PL1, Trans1);
                        await ConsultaReversa(PL1, usuario, "Ubicacion", "PILI");
                        StateHasChanged();
                    }
                }
                else
                {
                }
            }
            else
            { 
            }
        }


        public List<Inv_Prod_Cajas> LlaveList = new List<Inv_Prod_Cajas>();

        public async Task<List<Inv_Prod_Cajas>> TarimaEnInventario(int opcion, string LotSerial, int Cantidad)
        {
            if (!(string.IsNullOrEmpty(LotSerial)))
            {
                var response = await HttpClient.GetFromJsonAsync<List<Inv_Prod_Cajas>>($"TarimaEnInventario/Inv_Prod_Cajas/{opcion}/{LotSerial}/{Cantidad}");
                LlaveList = response.ToList();
                Console.WriteLine("La lista tiene " + LlaveList.Count());

                foreach (var index in LlaveList)
                {
                    key = Convert.ToString(index.RowId);
                }               
            }
            return LlaveList;
        }

        public async Task<List<Error>> Embarcado(int Opcion, string NumEmbarque, string LotSerial, int Cantidad, string Trans1, string usuario)
        {
            //Cambia estado de la Tarima de Surtido (S) a Embarcado (E) con la opcion 1
            //Cambia estado de la Tarima de Embarcado (E) a Surtido (S) con la opcion 2
            var response = await HttpClient.GetFromJsonAsync<List<Error>>($"Embarque/Embarque/{Opcion}/{NumEmbarque}/{LotSerial}/{Cantidad}/{Trans1}/{usuario}");
            ErrorList = response.ToList();
            Console.WriteLine("La lista tiene " + ErrorList.Count());

            foreach (var index in ErrorList)
            {
                nErrorInv = index.ERROR_NUMBER;
                nErrorMsg = index.ERROR_MESSAGE;
            }

            return ErrorList;
        }


        ////public async Task<List<Error>> EmbarcaTarima(string key, string usuario)
        ////{
        ////    //Cambia estado de la Tarima de Surtido (S) a Embarcado (E), Opcion 117
        ////    var response = await HttpClient.GetFromJsonAsync<List<Error>>($"EmbarcaTarima/Inv_Prod_Cajas/{key}/{usuario}");
        ////    ErrorList = response.ToList();
        ////    Console.WriteLine("La lista tiene " + ErrorList.Count());

        ////    foreach (var index in ErrorList)
        ////    {
        ////        nErrorInv = index.ERROR_NUMBER;
        ////        nErrorMsg = index.ERROR_MESSAGE;
        ////    }

        ////    return ErrorList;
        ////}

        public async Task<List<Inv_Prod_Cajas>> ConsultaEmbarcado(int opcion, string PL1, string Trans1)
        {//Opcion 119, Consulta las cajas que han sido embarcadas
            var response = await HttpClient.GetFromJsonAsync<List<Inv_Prod_Cajas>>($"ConsultaEmbarcado/Embarque/{opcion}/{PL1}/{Trans1}");
            LlaveList = response.ToList();
            Console.WriteLine("La lista tiene " + LlaveList.Count());            
            return LlaveList;
        }

        public async Task<List<Inv_Prod_Cajas>> ConfirmaEmbarque(string PL1)
        {
            if (!(string.IsNullOrEmpty(Trans1.Trim())))
            {
                if (!(string.IsNullOrEmpty(PL1.Trim())))
                {
                    Errores = false;
                    await ValidaInsertPallet_SP();                    
                }
            }
            return LlaveList;
        }

        InsertaPalletsPickeo insertaPalletsPickeo = new InsertaPalletsPickeo();
        public async Task<List<ErrorPL3>> ValidaInsertPallet_SP()
        {
            insertaPalletsPickeo.Opcion = 1;
            insertaPalletsPickeo.PL = PL1;
            insertaPalletsPickeo.Almacen = "MTY";
            insertaPalletsPickeo.Usuario = usuario;
            insertaPalletsPickeo.Cliente = "Vesu";

            var response = await HttpClient.PostAsJsonAsync<InsertaPalletsPickeo>($"InsertaPallets_Pickeo/Pick_List/", insertaPalletsPickeo);
            ErrorPLList3 = await response.Content.ReadFromJsonAsync<List<ErrorPL3>>();
            Console.WriteLine("La lista tiene " + ErrorPLList3.Count());

            foreach (var index in ErrorPLList3)
            {
                nErrorInv = index.ERROR_INV;
                nErrorMsg = index.ERROR_MESSAGE;
            }

            if (nErrorInv < 0)
            {
                //falta condicion donde el usuario acepte o no cerrar 
                //if true{                
                OpenDialogPallet1();
                // } else Errores = false;                
            }
            else if (nErrorInv > 0)
            {
                Errores = false;
                OpenDialogPallet();
            }            

            return ErrorPLList3;
        }

        public void OpenDialogPallet2()
        {
            dialogIsOpenPallet2 = true;
        }
        public void CloseDialogPallet2()
        {            
            dialogIsOpenPallet2 = false;
        }
        public void OpenDialogPallet1()
        {
            dialogIsOpenPallet1 = true;
        }
       
        public async Task AceptaDialogPallet1()
        {
            Errores = false;

            await InsertPallet_SP();
            if (Errores == true)
            {                               
                await ConsultaReversa(PL1, usuario, "Ubicacion", "PILI");
                if (InvProdCajas.Count() <= 0)
                {
                    await CerrarPL();
                }
                else 
                {
                    nErrorMsg = "Desea generar una lista de PutAwait?";
                    OpenDialogPallet2();
                }
            }
            else
            {
                nErrorMsg = "No se ha Cerrado correctamente el embarque..." + Trans1;
                OpenDialogPallet();
            }
            dialogIsOpenPallet1 = false;
        }

        public async Task CreaReversaPL()
        {
            foreach (var index in InvProdCajas)
            {
                await TarimaEnInventario(116, index.Lote_Prov, index.Cantidad);
                if (LlaveList.Count > 0)
                {
                    await GenerarPutAwaitPLReversa(PL1, usuario, key, "Emb");
                }
            }
            CloseDialogPallet2();
        }

        CreaPutAwaitKey creaPutAwaitkey = new CreaPutAwaitKey();
        public async Task<List<Error>> GenerarPutAwaitPLReversa(string pl, string usuario, string key, string pantalla)
        {
            creaPutAwaitkey.opcion = pantalla;
            creaPutAwaitkey.Ola_Num = pl;
            creaPutAwaitkey.Usuario_ID = usuario;
            creaPutAwaitkey.key = key;

            var response = await HttpClient.PostAsJsonAsync<CreaPutAwaitKey>($"GenerarPutAwaitPLReversa/PutAwaitList/", creaPutAwaitkey);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Success: {response.Headers.Location}");
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode}. Please try again.");
            }

            foreach (var index in ErrorList)
            {
                nErrorNum = index.ERROR_NUMBER;
                nErrorMsg = index.ERROR_MESSAGE;

            }
            return ErrorList;
        }
        public void CloseDialogPallet1()
        {
            Errores = false;
            dialogIsOpenPallet1 = false;
        }


        public void OpenDialogPallet()
        {
            dialogIsOpenPallet = true;
        }
        public void CloseDialogPallet()
        {            
            dialogIsOpenPallet = false;
        }
        
        InsertaCajasPickeo InsertaCajasPickeo = new InsertaCajasPickeo();
        public List<ErrorPL3> ErrorPLList3 = new List<ErrorPL3>();
        
        public async Task InsertPallet_SP()
        {
            Errores = false;

            insertaPalletsPickeo.Opcion = 2;
            insertaPalletsPickeo.PL = PL1;
            insertaPalletsPickeo.Almacen = "MTY";
            insertaPalletsPickeo.Usuario = usuario;
            insertaPalletsPickeo.Cliente = "Vesu";

            var response = await HttpClient.PostAsJsonAsync<InsertaPalletsPickeo>($"InsertaPallets_Pickeo2/Pick_List/", insertaPalletsPickeo);
            ErrorList = await response.Content.ReadFromJsonAsync<List<Error>>();
            Console.WriteLine("La lista tiene " + ErrorList.Count());

            foreach (var index in ErrorList)
            {
                nErrorInv = index.ERROR_NUMBER;
                nErrorMsg = index.ERROR_MESSAGE;
            }

            if (nErrorInv != 0)
            {
                OpenDialogPallet();
            }
            else
            {
                Errores = true;
            }            
        }
        
        CierraPL cierraPL = new CierraPL();
        public async Task CerrarPL()
        {
            Errores = false;
            nErrorMsg = "Confirma el Cierre de PickList?";
            //        //if (DialogResult.Yes == MessageBox.Show(strMsg, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))            
            await ValidaCierraOrden_SP();
            if (Errores == true)
            {
                await CierraOrden_SP();
                if (Errores == true)
                {
                    nErrorMsg = "Se ha Cerrado la PL correctamente...";
                    OpenDialogCierraPL();
                }
            }
        }

        public async Task ValidaCierraOrden_SP()
        {
            cierraPL.Opcion = 1;
            cierraPL.PL = PL1;
            cierraPL.Usuario = usuario;
            cierraPL.Cliente = "Vesu";

            var response = await HttpClient.PostAsJsonAsync<CierraPL>($"CierraPickList/Pick_List/", cierraPL);
            ErrorList = await response.Content.ReadFromJsonAsync<List<Error>>();
            Console.WriteLine("La lista tiene " + ErrorList.Count());

            foreach (var index in ErrorList)
            {
                nErrorInv = index.ERROR_NUMBER;
                nErrorMsg = index.ERROR_MESSAGE;
            }

            if (nErrorInv < 0)
            {//falta mensaje donde user acepte 
                //if true {
                Errores = true;
                //} else Errores =false;}
            }
            else if (nErrorInv > 0)
            {
                Errores = false;
            }
            OpenDialogCierraPL();
        }
                       
        public void OpenDialogCierraPL()
        {            
            dialogIsOpenCierraPL = true;
        }
        
        public async Task CerrarPallet()
        {
            Errores = false;

            //await ValidaInsertPallet_SP();
            //if (Errores == true)
            //{
            //    await InsertPallet_SP();
            if (Errores == true)
            {
                await CerrarPL();
                //nErrorMsg = "Se ha Cerrado correctamente la PL...";
                //OpenDialogPallet();
            }
            //}
        }

        ////Rutinas ComboBox EmbarqueXCerrar
        
        public async Task EmbarqueXCerrar(string Emb)
        {
            if (string.IsNullOrEmpty(Emb.Trim()))
            {
                await CreaNumEmbarque();
            }
            CajaEmb = Emb;
            StateHasChanged();
        }

        
        public List<NumEmbarque> EmbarqueXCerrarList = new List<NumEmbarque>();
        public async Task<List<NumEmbarque>> EmbarqueXCerrar1(string Emb)
        {
            //StoreProcedure sp_Consultas, parametros: opcion 123.
            var response = await HttpClient.GetFromJsonAsync<List<NumEmbarque>>($"EmbarqueXCerrar1/Embarque/{usuario}");
            EmbarqueXCerrarList = response.ToList();
            Console.WriteLine("La lista tiene" + EmbarqueXCerrarList.Count());
            return EmbarqueXCerrarList;
        }

        ////Rutinas ComboBox PL Pendientes
        public List<Pick_List_Num> PLPendList = new List<Pick_List_Num>();
        public async Task<List<Pick_List_Num>> PLPendiente(string usuario)
        {
            //StoreProcedure sp_Consultas, parametros: opcion 108.
            var response = await HttpClient.GetFromJsonAsync<List<Pick_List_Num>>($"PLPendiente/Pick_List/{usuario}");
            PLPendList = response.ToList();
            Console.WriteLine("La lista tiene" + PLPendList.Count());
            return PLPendList;
        }


        /////// Rutinas de Boton Detalle Orden

        //bool dialogIsOpen = false; //Dialogo de 
        
        ///// Rutinas de Boton Ubicacion              
        public List<Cons_Inv_Prod_Cajas> InvProdCajas = new List<Cons_Inv_Prod_Cajas>();
        public List<NumEmbarque> NumEmbarqueList = new List<NumEmbarque>();
        public List<Error> InvProdCajasError = new List<Error>();
        public List<ErrorCC> InvProdCajasErrorCC = new List<ErrorCC>();        
        public List<Error> ErrorList = new List<Error>();

        bool Errores = true;
 
        //bool dialogIsOpenOrden = false; //Dialogo de Orden
        //bool dialogIsOpenCajPendPallet = false; //Dialogo de Cajas pendientes en Pallet 
        //bool dialogIsOpenCierraPallet = false; //Dialogo de Cierra Pallet 
        //bool dialogIsOpenPalletsEtiqueta = false; //Dialogo de Pallet Etiquetas

        public bool NoCerrarPallet = true;
        
        int nCajas = 0, nPallet = 0;
        
        public List<CajaPallet> CajaPalletList = new List<CajaPallet>();
        public async Task<List<CajaPallet>> ValidaExistenciaDeCajasPendientesEnPallet(string orden, string usuario, string ubicacion, string cliente)
        {
            //StoreProcedure sp_Consultas, parametros: opcion 9
            var response = await HttpClient.GetFromJsonAsync<List<CajaPallet>>($"CajasPendientesEnPallet/Inv_Prod_Cajas/{orden}/{usuario}/{ubicacion}/{cliente}");
            CajaPalletList = response.ToList();
            Console.WriteLine("La lista tiene " + CajaPalletList.Count());

            foreach (var index in CajaPalletList)
            {

                nCajas = index.CAJAS_CONTAR;
                nPallet = index.PALLETS_CONTAR;
            }

            return CajaPalletList;
        }

        public async Task<List<ErrorCC>> InsertaPallet_SP()
        {
            InsertaPallet InsertaPallet = new InsertaPallet();
            InsertaPallet.orden = orden;
            InsertaPallet.ubicacion = ubicacion;
            InsertaPallet.Almacen = "MTY";
            InsertaPallet.Usuario = usuario;
            InsertaPallet.Cliente = "Vesu";

            var response = await HttpClient.PostAsJsonAsync<InsertaPallet>($"InsertaPallets/Inv_Prod_Cajas/", InsertaPallet);
            InvProdCajasErrorCC = await response.Content.ReadFromJsonAsync<List<ErrorCC>>();
            Console.WriteLine("La lista tiene " + InvProdCajasErrorCC.Count());

            foreach (var index in InvProdCajasErrorCC)
            {
                ErrorNum = index.ERROR_NUMBER;
                ErrorMsg = index.ERROR_MESSAGE;
            }

            return InvProdCajasErrorCC;
        }

        public async Task<List<Error>> ImprimeEtiquetas()
        {
            InsertaPalletsEtiqueta InsertaPalletsEtiqueta = new InsertaPalletsEtiqueta();
            InsertaPalletsEtiqueta.orden = orden;
            InsertaPalletsEtiqueta.Num_Pallet = Convert.ToInt32(pallet + 1);
            InsertaPalletsEtiqueta.Usuario = usuario;
            InsertaPalletsEtiqueta.Cliente = "Vesu";

            var response = await HttpClient.PostAsJsonAsync<InsertaPalletsEtiqueta>($"InsertaPalletEtiqueta/Inv_Prod_Cajas/", InsertaPalletsEtiqueta);
            InvProdCajasError = await response.Content.ReadFromJsonAsync<List<Error>>();
            Console.WriteLine("La lista tiene " + InvProdCajasError.Count());

            foreach (var index in InvProdCajasError)
            {                
                ErrorNum = index.ERROR_NUMBER;
                ErrorMsg = index.ERROR_MESSAGE;
            }
            return InvProdCajasError;
        }


        //// Rutinas de Boton Cerrar Orden
        bool dialogIsOpenOrdComp = false; //Dialogo de Orden Completa
        bool dialogIsOpenCierraOrden = false; //Dialogo de Cierra Orden 
        bool dialogIsOpenCuentaCaja = false; //Dialogo de Cierra Orden con cajas

        bool NoCerrarOrden = false; //Cierra o no una orden incompleta
        bool NoCuentaCaja = false; //Confirma Cierre de orden con cajas

        public List<CierraOrden> CierraOrdenList = new List<CierraOrden>();
        public List<CuentaCajas> CuentaCajasList = new List<CuentaCajas>();
        CreaPutAwait creaPutAwait = new CreaPutAwait();

        int nPzasOrden = 0;
        int nPzasProcesadas = 0;
        int nLinIncompletas = 0;
        int nCuentaCaja = 0;
        
        short nErrorNum = 0;
        public async Task<List<Error>> GeneraPutAwait()
        {
            creaPutAwait.Ola_Num = orden;
            creaPutAwait.Usuario_ID = usuario;

            var response = await HttpClient.PostAsJsonAsync<CreaPutAwait>($"GeneraPutAwait/PutAwaitList/", creaPutAwait);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Success: {response.Headers.Location}");
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode}. Please try again.");
            }
            
            foreach (var index in ErrorList)
            {
                nErrorNum = index.ERROR_NUMBER;
                nErrorMsg = index.ERROR_MESSAGE;

            }
            return ErrorList;
        }

        public async Task<List<CierraOrden>> ValidaOrdenCompleta()
        {
            //StoreProcedure sp_Consultas, parametros: opcion 11
            var response = await HttpClient.GetFromJsonAsync<List<CierraOrden>>($"ValidaOrdenCompleta/OC_Detalle/{orden}");
            CierraOrdenList = response.ToList();
            Console.WriteLine("La lista tiene " + CierraOrdenList.Count());

            foreach (var index in CierraOrdenList)
            {
                nLinIncompletas = index.LINEAS_INCOMPLETAS;
                nPzasOrden = index.PZAS_ORDEN;
                nPzasProcesadas = index.PZAS_PROCESADAS;
            }
            return CierraOrdenList;
        }

        public async Task<List<CuentaCajas>> ValidaExistenciaDeCajasCerradas()
        {
            //StoreProcedure sp_Consultas, parametros: opcion 10
            var response = await HttpClient.GetFromJsonAsync<List<CuentaCajas>>($"CuentaCajas/Inv_Prod_Cajas/{orden}");
            CuentaCajasList = response.ToList();
            Console.WriteLine("La lista tiene " + CuentaCajasList.Count());

            foreach (var index in CuentaCajasList)
            {
                nCuentaCaja = index.CAJAS_CONTAR;
            }
            return CuentaCajasList;
        }

        public async Task<List<Error>> CierraOrden_SP()
        {
            CierraOrdenCompleta CierraOrdenCompleta = new CierraOrdenCompleta();
            CierraOrdenCompleta.orden = orden;
            CierraOrdenCompleta.usuario = usuario;
            CierraOrdenCompleta.cliente = "Vesu";

            var response = await HttpClient.PostAsJsonAsync<CierraOrdenCompleta>($"CierraOrden/OC_Cab/", CierraOrdenCompleta);
            InvProdCajasError = await response.Content.ReadFromJsonAsync<List<Error>>();
            Console.WriteLine("La lista tiene " + InvProdCajasError.Count());

            foreach (var index in InvProdCajasError)
            {
                ErrorNum = index.ERROR_NUMBER;
                ErrorMsg = index.ERROR_MESSAGE;
            }
            CloseDialogOrdComp();

            if (ErrorNum == 0)
            {
                ErrorMsg = "Pick List cerrada y Embarcada...";
                OpenDialogCierraOrden();
                ubicacion = "";
            }

            return InvProdCajasError;
        }

        public void OpenDialogOrdComp()
        {
            dialogIsOpenOrdComp = true;
        }
        public void CloseDialogOrdComp()
        {
            NoCerrarOrden = false;
            dialogIsOpenOrdComp = false;
        }
        public void AceptaDialogOrdComp()
        {
            NoCerrarOrden = true;
            dialogIsOpenOrdComp = false;
        }

        public void OpenDialogCuentaCaja()
        {
            dialogIsOpenCuentaCaja = true;
        }
        public void CloseDialogCuentaCaja()
        {
            NoCuentaCaja = false;
            dialogIsOpenCuentaCaja = false;
        }
        public void AceptaDialogCuentaCaja()
        {
            NoCuentaCaja = true;
            dialogIsOpenCuentaCaja = false;
        }

        public void OpenDialogCierraOrden()
        {
            dialogIsOpenCierraOrden = true;
        }
        public void CloseDialogCierraOrden()
        {
            dialogIsOpenCierraOrden = false;
        }

    }
}