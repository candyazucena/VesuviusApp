using MatBlazor;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using VesuviusApp.Client.Clases;
using VesuviusApp.Client.Services;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Client.Pages.Operations
{
    public partial class Pickeo
    {
        [Inject] HttpClient HttpClient { get; set; }
        [Inject] ApiSession ApiSession { get; set; }

        clsFormat objFormat = new clsFormat();        

        string descripcion = "", LotSerial = "", PL = "";
        string key;
                       
        short nErrorNum = 0;
        private string _currentSelectedTask;

        String[] arrMsg = { "", "" };

        bool dialogIsOpenPL = false; //Dialogo de Valida PickList
        bool dialogIsOpenProd = false; //Dialogo de Valida Producto
        bool dialogIsOpenUbi = false; //Dialogo de Valida Ubicacion
        bool dialogIsOpenLinea = false; //Dialogo Valida Linea a pickear
        bool dialogIsOpenLotNDOrig = false; //Dialogo Valida Lote Original
        bool dialogIsOpenLotProvOrig = false; //Dialogo Valida Lote Prov Original        
        bool dialogIsOpenLotProvReal = false; //Dialogo Valida Lote Prov Real
        bool dialogIsOpenCantOrig = false; //Dialogo Valida Cantidad Original
        bool dialogIsOpenCantReal = false; //Dialogo Valida Cantidad Real
        bool dialogIsOpenStage = false; //Dialogo Valida Ubicacion Stage
        bool dialogIsOpenValMsg = false; //Dialogo Valida ----
        bool dialogIsOpenValMsg1 = false; //Dialogo Valida ----
        bool dialogIsOpenValMsg_2 = false; //Dialogo Valida Cantidad superada en PL
        bool dialogIsOpenValMsg2 = false; //Dialogo Valida Errores en PL
        bool dialogIsOpenValCantReal = false; //Dialogo Valida Cantidad Real en Linea de PL
        bool dialogIsOpenInsCajaPL = false; //Dialogo Caja en PL
        bool dialogIsOpenCierraPL = false; //Dialogo Valida Cierra PL

        public List<CompUbicacion> CompUbicacionList = new List<CompUbicacion>();
        public void CloseDialogPallet1()
        {
            Errores = false;
            dialogIsOpenPallet1 = false;
        }
        public void CloseDialogPallet()
        {
            Errores = false;
            dialogIsOpenPallet = false;
        }

        protected override async Task OnInitializedAsync()        
        {
            var result = await ApiSession.GetUserName();
            InsertaCajasPickeo.Usuario = result.Value;

            await PLPendiente(InsertaCajasPickeo.Usuario);

            InsertaCajasPickeo.Cliente = "Vesu";
        }

        public List<Error> ErrorList = new List<Error>();
        public List<ErrorPL> ErrorPLList = new List<ErrorPL>();        
        public List<Pick_List_Line> DetPLList = new List<Pick_List_Line>();

        InsertaCajasPickeo InsertaCajasPickeo = new InsertaCajasPickeo();

        short nErrorInv = 0;
        string nErrorMsg = "", nErrorRowID = "", Msg = "";
        public string glLinea = "";

        int nSum = 0, Cantidad = 0;
        bool showView = true;

        //Rutinas ComboBox PL Pendientes
        public List<Pick_List_Num> PLPendList = new List<Pick_List_Num>();
        public async Task<List<Pick_List_Num>> PLPendiente(string usuario)
        {
            //StoreProcedure sp_Consultas, parametros: opcion 108.
            var response = await HttpClient.GetFromJsonAsync<List<Pick_List_Num>>($"PLPendiente/Pick_List/{usuario}");
            PLPendList = response.ToList();
            Console.WriteLine("La lista tiene" + PLPendList.Count());
            return PLPendList;
        }
       
        public bool Errores = false;
        public bool CantSuperada = false;
        public bool flagValMsg = false;
        public bool flagValMsg1 = false;
        public bool nResult = false;
        public bool flagValidaCantidad = false;

        public async Task<List<Error>> AceptarPickeo()
        {
            await ValidaRegistro();
            if (Errores == true)
            {                
                await ValidaInsertCaja_SP(1);//Valida datos
                if (nErrorInv.Equals(0))
                {
                    await InsertCaja_SP();
                    if (Errores == true)
                    {
                        nErrorMsg = "Tarima Surtida";
                        OpenDialogInsCajaPL();
                    }                                                                      
                }
            }
            //InsertaCajasPickeo.UbiOrig = "";
            //InsertaCajasPickeo.UbiReal = "";
            //InsertaCajasPickeo.LoteNDReal = "";
            //InsertaCajasPickeo.LoteNitto = "";
            //InsertaCajasPickeo.LoteProv = "";
            //InsertaCajasPickeo.LotePReal = "";
            //InsertaCajasPickeo.Cantidad = 0;
            //InsertaCajasPickeo.CantReal = 0;
            return ErrorList;
        }


        public async Task<List<Error>> ValidaRegistro()
        {
            InsertaCajasPickeo.Key = "";
            InsertaCajasPickeo.LoteNDReal = "";
            InsertaCajasPickeo.UbiReal = "";

            if (string.IsNullOrEmpty(InsertaCajasPickeo.PL))
            {
                OpenDialogPL();
                return null;
            }
            
            if (string.IsNullOrEmpty(InsertaCajasPickeo.Producto))
            {
                OpenDialogProd();
                return null;
            }

            if (string.IsNullOrEmpty(InsertaCajasPickeo.Linea))                 
            {
                OpenDialogLinea();
                return null;
            }

            if (string.IsNullOrEmpty(InsertaCajasPickeo.UbiOrig))
            {
                OpenDialogUbi();
                return null;
            }

            if (string.IsNullOrEmpty(InsertaCajasPickeo.UbiReal))
            {
                InsertaCajasPickeo.UbiReal = InsertaCajasPickeo.UbiOrig.Trim();
            }

            if (string.IsNullOrEmpty(InsertaCajasPickeo.LoteNitto))
            {
                OpenDialogLotNDOrig();
                return null;
            }

            if (string.IsNullOrEmpty(InsertaCajasPickeo.LoteNDReal))
            {
                InsertaCajasPickeo.LoteNDReal = InsertaCajasPickeo.LoteNitto.Trim();
            }

            if (string.IsNullOrEmpty(InsertaCajasPickeo.LoteProv))
            {
                OpenDialogLotProvOrig();
                return null;
            }

            if (string.IsNullOrEmpty(InsertaCajasPickeo.LotePReal))
            {
                InsertaCajasPickeo.LotePReal = InsertaCajasPickeo.LoteProv.Trim();
            }

            if (string.IsNullOrEmpty(InsertaCajasPickeo.Cantidad.ToString()))
            {
                OpenDialogCantOrig();
                return null;
            }

            if (Convert.ToInt32(InsertaCajasPickeo.Cantidad.ToString()) < 0)
            {
                OpenDialogCantOrig();
                return null;
            }

            if (string.IsNullOrEmpty(InsertaCajasPickeo.CantReal.ToString()))
            {
                OpenDialogCantReal();
                return null;
            }

            if (Convert.ToInt32(InsertaCajasPickeo.CantReal.ToString()) <= 0)
            {
                OpenDialogCantReal();
                return null;
            }

            if (string.IsNullOrEmpty(InsertaCajasPickeo.Stage).Equals(""))
            {
                OpenDialogStage();
                return null;
            }

            Errores = true;

            return ErrorList;
        }

        
        public async Task<List<ErrorPL>> ValidaInsertCaja_SP(int fnOpcion)
        {
            Errores = false;
            int lcCantidad = 0;
            InsertaCajasPickeo.TipoAfecta = "";
            InsertaCajasPickeo.Opcion = fnOpcion;
            //InsertaCajasPickeo.LoteNDReal = "";

            if (objFormat.EsNumerico(InsertaCajasPickeo.CantReal.ToString()))
            {               
                lcCantidad = Convert.ToInt32(Cantidad.ToString());
                InsertaCajasPickeo.Cantidad = Convert.ToInt32(InsertaCajasPickeo.CantReal.ToString());
            }

            var response = await HttpClient.PostAsJsonAsync<InsertaCajasPickeo>($"InsertaCajas_Pickeo/Pick_List/", InsertaCajasPickeo);
            ErrorPLList = await response.Content.ReadFromJsonAsync<List<ErrorPL>>();
            Console.WriteLine("La lista tiene " + ErrorPLList.Count());

            foreach (var index in ErrorPLList)
            {
                nErrorInv = index.ERROR_INV;
                nErrorMsg = index.ERROR_MESSAGE;
                nErrorRowID = index.ROW_ID;
            }

            String[] arrMsg = nErrorMsg.ToString().Split('@');

            if (nErrorInv < 0)
            {
                switch (nErrorInv)
                {
                    case -1:

                        Msg = arrMsg[0].ToString();

                        OpenDialogValMsg();                        
                        break;
                    case -2:

                        Msg = arrMsg[1].ToString();
                        OpenDialogValMsg_2();
                        if (CantSuperada == true)
                        {
                            if (fnOpcion == 1) InsertaCajasPickeo.TipoAfecta = "CP";  // CAJA COMPLETA
                            InsertaCajasPickeo.Key = nErrorRowID.Trim();
                            Errores = true;
                        }
                        break;
                }
            }

            else if (nErrorInv > 0)
            {
                OpenDialogValMsg2();
                Errores = false;
            }

            else
            {
                if (fnOpcion == 1)
                {
                    if (lcCantidad.Equals(InsertaCajasPickeo.Cantidad))
                    {
                        InsertaCajasPickeo.TipoAfecta = "CP"; // CAJA COMPLETA
                    }
                    else
                    {
                        InsertaCajasPickeo.TipoAfecta = "PR";  //CAJA PARTIDA
                    }
                    InsertaCajasPickeo.Key = nErrorRowID.Trim();
                }
                Errores = true;
            }

            return ErrorPLList;
        }

        public async Task<List<Error>> ConfirmaPickeo()
        {
            await InsertCaja_SP();
            if (nErrorInv.Equals(0))
            {
                nErrorMsg = "Tarima Surtida";
                OpenDialogInsCajaPL();
            }            
            dialogIsOpenValMsg = false;
            return ErrorList;
        }        
        
        public async Task<List<Error>> InsertCaja_SP()
        {
            int lcCantidad = 0;

            InsertaCajasPickeo.Opcion = 2;
            InsertaCajasPickeo.Folio = Convert.ToInt64("-1");

            if (objFormat.EsNumerico(InsertaCajasPickeo.CantReal.ToString()))
            {
                lcCantidad = Convert.ToInt32(Cantidad.ToString());
                InsertaCajasPickeo.Cantidad = Convert.ToInt32(InsertaCajasPickeo.CantReal.ToString());
            }

            var response = await HttpClient.PostAsJsonAsync<InsertaCajasPickeo>($"InsertaCajas_Pickeo_Op2/Pick_List/", InsertaCajasPickeo);
            ErrorList = await response.Content.ReadFromJsonAsync<List<Error>>();
            Console.WriteLine("La lista tiene " + ErrorList.Count());

            foreach (var index in ErrorList)
            {
                nErrorInv = index.ERROR_NUMBER;
                nErrorMsg = index.ERROR_MESSAGE;
            }

            return ErrorList;
        }

        public void OpenDialogPL()
        {
            dialogIsOpenPL = true;
        }
        public void CloseDialogPL()
        {
            dialogIsOpenPL = false;
        }

        public void OpenDialogPLReversa()
        {
            dialogIsOpenPLReversa = true;
        }
       
        public async Task CloseDialogPLReversa()
        {
            await TarimaEnInventario(116, LotSerial, Cantidad);
            if (LlaveList.Count > 0)
            {
                await GenerarPutAwaitPLReversa(InsertaCajasPickeo.PL, InsertaCajasPickeo.Usuario, key, "PL");
            }
            
            dialogIsOpenPLReversa = false;
        }

        public void DialogPLReversa()
        {
            dialogIsOpenPLReversa = false;
        }

        public void OpenDialogProd()
        {
            dialogIsOpenProd = true;
        }
        public void CloseDialogProd()
        {
            dialogIsOpenProd = false;
        }

        public void OpenDialogUbi()
        {
            dialogIsOpenUbi = true;
        }
        public void CloseDialogUbi()
        {
            dialogIsOpenUbi = false;
        }

        public void OpenDialogLinea()
        {
            dialogIsOpenLinea = true;
        }
        public void CloseDialogLinea()
        {
            dialogIsOpenLinea = false;
        }

        public void OpenDialogLotNDOrig()
        {
            dialogIsOpenLotNDOrig = true;
        }
        public void CloseDialogLotNDOrig()
        {
            dialogIsOpenLotNDOrig = false;
        }

        public void OpenDialogLotProvOrig()
        {
            dialogIsOpenLotProvOrig = true;
        }
        public void CloseDialogLotProvOrig()
        {
            dialogIsOpenLotProvOrig = false;
        }

        public void OpenDialogCantOrig()
        {
            dialogIsOpenCantOrig = true;
        }
        public void CloseDialogCantOrig()
        {
            dialogIsOpenCantOrig = false;
        }

        public void OpenDialogCantReal()
        {
            dialogIsOpenCantReal = true;
        }
        public void CloseDialogCantReal()
        {
            dialogIsOpenCantReal = false;
        }

        public void OpenDialogStage()
        {
            dialogIsOpenStage = true;
        }
        public void CloseDialogStage()
        {
            dialogIsOpenStage = false;
        }
        
        public void CloseDialogLotProvReal()
        {
            dialogIsOpenLotProvReal = false;
        }

        public void OpenDialogValMsg()
        {
            dialogIsOpenValMsg = true;
        }
        
        public async Task AceptarDialogValMsg()
        {
            InsertaCajasPickeo.TipoAfecta = "PR";  //CAJA PARTIDA
            InsertaCajasPickeo.Key = nErrorRowID;

            await ConfirmaPickeo();           
        }
        public async Task CloseDialogValMsg()
        {
            InsertaCajasPickeo.TipoAfecta = "CP";  //CAJA COMPLETA
            InsertaCajasPickeo.Key = nErrorRowID;

            await ConfirmaPickeo();
        }
        public void OpenDialogValMsg1()
        {
            flagValMsg1 = true;
            dialogIsOpenValMsg1 = true;
        }
       
        public void OpenDialogValMsg_2()
        {
            CantSuperada = true;
            dialogIsOpenValMsg_2 = true;
        }
        public void CloseDialogValMsg_2()
        {
            CantSuperada = false;
            dialogIsOpenValMsg_2 = false;
        }

        public void OpenDialogValMsg2()
        {
            CantSuperada = true;
            dialogIsOpenValMsg2 = true;
        }
        public void CloseDialogValMsg2()
        {
            CantSuperada = false;
            dialogIsOpenValMsg2 = false;
        }

        public void AceptaDialogValCantReal()
        {
            flagValidaCantidad = true;
            dialogIsOpenValCantReal = true;
        }
        public void OpenDialogValCantReal()
        {
            flagValidaCantidad = true;
            dialogIsOpenValCantReal = true;
        }
        public void CloseDialogValCantReal()
        {
            flagValidaCantidad = false;
            dialogIsOpenValCantReal = false;
        }

        public void OpenDialogInsCajaPL()
        {
            InsertaCajasPickeo.LotePReal = "";
            InsertaCajasPickeo.UbiReal = "";
            InsertaCajasPickeo.LoteNDReal = "";
            dialogIsOpenInsCajaPL = true;
        }
        public void CloseDialogInsCajaPL()
        {
            dialogIsOpenInsCajaPL = false;
        }


        //Rutinas Boton Cerrar Pallet        
        bool dialogIsOpenPallet = false; //Dialogo Valida Pallet
        bool dialogIsOpenPallet1 = false; //Dialogo Valida Pallet
        bool dialogIsOpenPLReversa = false; //Dialogo que despliega la reversa                      
        public void AceptaDialogPallet1()
        {
            Errores = true;
            dialogIsOpenPallet1 = true;
        }               

        bool dialogIsOpenDetPL = false; //Dialogo Detalle PL

        public async Task BuscarPL(string PL)
        {
            InsertaCajasPickeo.PL = PL;

            await BuscarPLPickeo();
            OpenDialogDetPL();            
        }

        public async Task<List<Pick_List_Line>> BuscarPLPickeo()
        {
            if (InsertaCajasPickeo.PL == "")
            {                
                return null;
            }
            //StoreProcedure sp_Consultas, parametros: opcion 18.
            var response = await HttpClient.GetFromJsonAsync<List<Pick_List_Line>>($"DetallePL/Pick_List_Line/{InsertaCajasPickeo.PL}");
            DetPLList = response.ToList();
            Console.WriteLine("La lista tiene" + DetPLList.Count());
            return DetPLList;
        }
        public void SelectionChangedEvent(object row)
        {
            if (row == null)
            {
                _currentSelectedTask = "";
            }
            else
            {
                //Obtengo los datos de la linea de la Pick List para el Pickeo del material.                                
                InsertaCajasPickeo.Linea = $"{((Pick_List_Line)row).PL_Linea_Num}";
                InsertaCajasPickeo.LoteNitto = $"{((Pick_List_Line)row).Lote1}";
                InsertaCajasPickeo.LoteProv = $"{((Pick_List_Line)row).Lote2}";
                InsertaCajasPickeo.Producto = $"{((Pick_List_Line)row).Producto}";
                InsertaCajasPickeo.UbiOrig = $"{((Pick_List_Line)row).Ubi}";          
                Cantidad = Convert.ToInt32($"{((Pick_List_Line)row).Qty_Orden}");
            }            
            CloseDialogDetPL();
        }
        void SortDataDetPL(MatSortChangedEvent sort)
        {
            DetPLList = DetPLList.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<VesuviusApp.Shared.Models.Pick_List_Line>
                    comparison = null;
                switch (sort.SortId)
                {
                    case "Linea_Num":
                        comparison = (s1, s2) => s1.PL_Linea_Num.CompareTo(s2.PL_Linea_Num);
                        break;
                    case "Producto":
                        comparison = (s1, s2) => s1.Producto.CompareTo(s2.Producto);
                        break;
                }
                if (comparison != null)
                {
                    if (sort.Direction == MatSortDirection.Desc)
                    {
                        DetPLList.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        DetPLList.Sort(comparison);
                    }
                }
            }
        }
        public void AceptaDialogDetPL()
        {
            Errores = true;
        }
        public void OpenDialogDetPL()
        {
            Errores = true;
            dialogIsOpenDetPL = true;
        }
        public void CloseDialogDetPL()
        {
            InsertaCajasPickeo.LotePReal = "";
            InsertaCajasPickeo.CantReal = 0; 
            Errores = false;
            dialogIsOpenDetPL = false;
        }

        //        //Rutinas Busca Descripcion de Producto
        public List<ProdDesc> ProdDescList = new List<ProdDesc>();
        public async Task<List<ProdDesc>> CargaProductoDesc()
        {
            if (string.IsNullOrEmpty(InsertaCajasPickeo.Producto)) { return null; }
            if (InsertaCajasPickeo.Producto.Length < 5) { return null; }

            var response = await HttpClient.GetFromJsonAsync<List<ProdDesc>>($"ProductoDescripcion/Prod_Mstr/{InsertaCajasPickeo.Producto}");
            ProdDescList = response.ToList();
            Console.WriteLine("La lista tiene" + ProdDescList.Count());

            foreach (var Lista in ProdDescList)
            {
                descripcion = Lista.Descripcion;
            }
            return ProdDescList;
        }

        
        //Rutinas Busca Ubicacion destino.       

        bool dialogUbi2 = false; //Dialogo de Ubicaciones Destino
        bool dialogUbi3 = false; //Dialogo de Ubicaciones Destino
        bool dialogIsOpenUbiStage = false; //Dialogo de Ubicaciones Destino

        public async Task<List<CompUbicacion>> BuscarUbicacion()
        {
            var response = await HttpClient.GetFromJsonAsync<List<CompUbicacion>>($"DetalleUbicacion/Ubi_Mstr/{30}/{"fijo"}/{"fijo"}");
            CompUbicacionList = response.ToList();
            Console.WriteLine("La lista tiene " + CompUbicacionList.Count());

            OpenDialogUbiStage();
            return CompUbicacionList;
        }

        void SortDataUbiStage(MatSortChangedEvent sort)
        {
            CompUbicacionList = CompUbicacionList.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<VesuviusApp.Shared.Models.CompUbicacion>
                    comparison = null;
                switch (sort.SortId)
                {
                    case "Ubi":
                        comparison = (s1, s2) => s1.Ubi.CompareTo(s2.Ubi);
                        break;
                    case "Tipo_Ubi":
                        comparison = (s1, s2) => s1.Tipo_Ubi.CompareTo(s2.Tipo_Ubi);
                        break;
                }
                if (comparison != null)
                {
                    if (sort.Direction == MatSortDirection.Desc)
                    {
                        CompUbicacionList.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        CompUbicacionList.Sort(comparison);
                    }
                }
            }
        }

        public void SelectionUbiStage(object row)
        {
            if (row == null)
            {
                _currentSelectedTask = "";
            }
            else
            {
                //Obtengo los datos de la linea de la Orden de Entrada para la recepcion del material.                
                InsertaCajasPickeo.Stage = $"{((CompUbicacion)row).Ubi}";
            }            
            CloseDialogUbiStage();
        }
        public void OpenDialogUbi2()
        {
            dialogUbi2 = true;
        }

        public void CloseDialogUbi2()
        {
            dialogUbi2 = false;
        }

        public void OpenDialogUbi3()
        {
            dialogUbi3 = true;
        }

        public void CloseDialogUbi3()
        {
            dialogUbi3 = false;
        }

        public void OpenDialogUbiStage()
        {
            dialogIsOpenUbiStage = true;
        }

        public void CloseDialogUbiStage()
        {
            dialogIsOpenUbiStage = false;
        }

        public List<Cons_Inv_Prod_Cajas> InvProdCajas = new List<Cons_Inv_Prod_Cajas>();

        public async Task ReversaPutAwait()
        {
            if (!(string.IsNullOrEmpty(InsertaCajasPickeo.PL.Trim())))
            {
                await ConsultaReversa(InsertaCajasPickeo.PL, InsertaCajasPickeo.Usuario, "Ubicacion", "PILI");
                if (InvProdCajas.Count() > 0)
                {
                    OpenDialogPLReversa();
                }
            }
            else
            {
                OpenDialogPL();
            }
        }
        public async Task<List<Cons_Inv_Prod_Cajas>> ConsultaReversa(string orden, string usuario, string ubicacion, string TipoOrden)
        {
            //StoreProcedure sp_Consultas, parametros: opcion 27
            var response = await HttpClient.GetFromJsonAsync<List<Cons_Inv_Prod_Cajas>>($"CajasInventario/Inv_Prod_Cajas/{27}/{orden}/{usuario}/{ubicacion}/{TipoOrden}");
            InvProdCajas = response.ToList();
            Console.WriteLine("La lista tiene " + InvProdCajas.Count());
            return InvProdCajas;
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
                if (!(string.IsNullOrEmpty(key)))
                {
                    await ReversaTarima(key, InsertaCajasPickeo.Usuario);
                }
            }
            return LlaveList;
        }

        public async Task<List<Error>> ReversaTarima(string key, string usuario)
        {
            var response = await HttpClient.GetFromJsonAsync<List<Error>>($"ReversaTarima/Inv_Prod_Cajas/{key}/{usuario}");
            ErrorList = response.ToList();
            Console.WriteLine("La lista tiene " + ErrorList.Count());

            foreach (var index in ErrorList)
            {
                nErrorInv = index.ERROR_NUMBER;
                nErrorMsg = index.ERROR_MESSAGE;
            }

            return ErrorList;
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
            await CloseDialogPLReversa();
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

        public void CloseDialogCierraPL()
        {
            Errores = false;
            dialogIsOpenCierraPL = false;
        }

        public void AceptaDialogCierraPL()
        {
            Errores = true;
        }
    }
}