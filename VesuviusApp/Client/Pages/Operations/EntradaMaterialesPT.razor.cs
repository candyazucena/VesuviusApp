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

    public partial class EntradaMaterialesPT
    {
        [Inject] HttpClient HttpClient { get; set; }
        [Inject] ApiSession ApiSession { get; set; }

        clsFormat objFormat = new clsFormat();
        
        public string producto = "", Lote = "", orden = "", FechaEmbarque = "", cajas = "", cliente = "", LoteProv = "", descripcion = "";
        public string ubicacion = "";
        public string pallet = "", Secuencia = "", Attributo1 = "", ErrorMsg = "", RowID = "";
        public int cantidad = 0;
        public short ErrorNum = 0;
        bool showView = true;

        string[] Key;

        //private String glTipoOrden = "CS"; //CS --> Creado por el Sistema.
        
        ApiLabelMatrix apiLabelMatrix = new ApiLabelMatrix();
        
        private String gl_ArrayKeysCajas;

        private string _currentSelectedTask;
        public Guid? selectedStationId { get; set; } = Guid.Empty;

        public bool IsLoading { get; set; }
        public List<Inv_Prod_Cajas> InvCaja = new List<Inv_Prod_Cajas>();
        public List<Ubi_Mstr> UbiValida = new List<Ubi_Mstr>();

        string usuario = "";
        Guid usuarioRowID = Guid.Empty;

        protected override async Task OnInitializedAsync()
        {
            var result = await ApiSession.GetUser();
            usuario = result.Value.UserName;
            usuarioRowID = result.Value.Id;

            //var stationName = await HttpClient.GetStringAsync("api/AppSettings/StationName");
            await GetStation();
            await CargaOrdPT(TipoOrden.Trim());
        }

        ///// Rutinas de Boton Detalle Orden

        bool dialogIsOpen = false; //Dialogo de Detalle de Orden de Entrada
        public async Task ConsultaDetalleOnClick(string ord)
        {
            orden = ord;
            if (!orden.Trim().Equals(""))
            {
                await DetalleOrden();
                OpenDialog();
                StateHasChanged();
            }
        }

        public List<OC_Detalle> DetalleList = new List<OC_Detalle>();

        public async Task<List<OC_Detalle>> DetalleOrden()
        {
            //StoreProcedure sp_Consultas, parametros: opcion 3, OC_NUM Numero de Orden (Nombre anterior CargarDetalle_SP)        
            var response = await HttpClient.GetFromJsonAsync<List<OC_Detalle>>($"DetalleOrden/OC_Detalle/{orden}");
            DetalleList = response.ToList();
            Console.WriteLine("La lista tiene" + DetalleList.Count());
            return DetalleList;
        }

        public void SelectionChangedEvent(object row)
        {
            if (row == null)
            {
                _currentSelectedTask = "";
            }
            else
            {
                //Obtengo los datos de la linea de la Orden de Entrada para la recepcion del material.
                //_currentSelectedTask = $"{((OC_Detalle)row).RowId}";
                pallet = "1";
                producto = $"{((OC_Detalle)row).Producto}";
                descripcion = $"{((OC_Detalle)row).Descripcion}";
                cantidad = Convert.ToInt32($"{((OC_Detalle)row).Qty_Orden}");
                cajas = $"{((OC_Detalle)row).Cajas}";
                //FechaEmbarque = $"{((OC_Detalle)row).Fecha_Creacion}";
            }
            this.StateHasChanged();
            CloseDialog();
        }

        public void OpenDialog()
        {
            dialogIsOpen = true;
        }

        public void CloseDialog()
        {
            dialogIsOpen = false;
        }

        void SortDataDetOrd(MatSortChangedEvent sort)
        {
            DetalleList = DetalleList.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<VesuviusApp.Shared.Models.OC_Detalle>
                    comparison = null;
                switch (sort.SortId)
                {
                    case "Linea_Num":
                        comparison = (s1, s2) => s1.Linea_Num.CompareTo(s2.Linea_Num);
                        break;
                    case "Producto":
                        comparison = (s1, s2) => s1.Producto.CompareTo(s2.Producto);
                        break;
                }
                if (comparison != null)
                {
                    if (sort.Direction == MatSortDirection.Desc)
                    {
                        DetalleList.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        DetalleList.Sort(comparison);
                    }
                }
            }
        }


        ///// Rutinas de Boton Ubicacion

        bool dialogUbi = false; //Dialogo de Ubicaciones
        bool dialogUbi1 = false; //Dialogo de Ubicaciones
        bool dialogUbi2 = false; //Dialogo de Ubicaciones
        bool dialogUbi3 = false; //Dialogo de Ubicaciones

        public async Task ConsultaUbiOnClick()
        {
            await BuscarUbicacion();
        }

        public List<Ubi_Mstr> UbiList = new List<Ubi_Mstr>();
        public List<CompUbicacion> CompUbicacionList = new List<CompUbicacion>();

        public async Task<List<CompUbicacion>> BuscarUbicacion()
        {
            if (producto.Trim().Equals(""))
            {
                OpenDialogUbi2();
                return null;
            }
            else
            {
                await fnGlValidaProducto(producto.ToString());
                if (ProdList.Count <= 0)
                {
                    OpenDialogUbi3();
                    return null;
                }
                else
                {
                    String strUbicLike = "%" + ubicacion.Trim() + "%";

                    var response = await HttpClient.GetFromJsonAsync<List<CompUbicacion>>($"DetalleUbicacion/Ubi_Mstr/{111}/{producto}/{strUbicLike.Trim()}");
                    CompUbicacionList = response.ToList();
                    Console.WriteLine("La lista tiene " + CompUbicacionList.Count());

                    OpenDialogUbi();
                    StateHasChanged();

                    return CompUbicacionList;
                }
            }
            StateHasChanged();
        }

        public List<Prod_Mstr> ProdList = new List<Prod_Mstr>();

        public async Task<List<Prod_Mstr>> fnGlValidaProducto(String strlcProducto)
        {
            var response = await HttpClient.GetFromJsonAsync<List<Prod_Mstr>>($"ExisteProducto/Prod_Mstr/{strlcProducto.Trim()}");
            ProdList = response.ToList();
            Console.WriteLine("La lista tiene " + ProdList.Count());
            return ProdList;
        }

        public void SelectionChangedEventUbi(object row)
        {
            if (row == null)
            {
                _currentSelectedTask = "";
            }
            else
            {
                //Obtengo los datos de la Ubicacion para la recepcion del material.
                //_currentSelectedTask = $"{((Ubi_Mstr)row).RowId}";
                ubicacion = $"{((CompUbicacion)row).Ubi}";
            }
            this.StateHasChanged();
            CloseDialogUbi();
        }

        public void OpenDialogUbi()
        {
            dialogUbi = true;
        }

        public void CloseDialogUbi()
        {
            dialogUbi = false;
        }

        public void OpenDialogUbi1()
        {
            dialogUbi1 = true;
        }

        public void CloseDialogUbi1()
        {
            dialogUbi1 = false;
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

        void SortDataUbi(MatSortChangedEvent sort)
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

        ///// Rutinas de Boton Inventario Cajas
        bool dialogInvCajaPrint = false; //Dialogo de Imprimir etiquetas
        bool dialogInvCajaSelecPrint = false; //Dialogo de Seleccionar Pallet para imprimir etiquetas
        bool dialogInvCajaValSelec = false; //Dialogo de Seleccionar Pallet Valido para imprimir etiquetas
        bool dialogInvCajaSelecPrintSi = false; //Dialogo de Pallet Seleccionados para Imprimir de etiquetas
        string strMsg = "";
        bool btnSiImprimir = false;
        int CantidadPorImprimir = 0;

        public struct label_struct
        {
            public string Product;
            public string Lot;
            public string LotProv;
            public int Quantity;
            public int LabelCount;
            public string ExpiryDate;
            public string CustomerName;
            public string Oum;
            public string sup;
            public string Wgh;
            public string SupLot;
            public string Hazmat;
            public string Almacenaje;
        }

        public label_struct[] ls_labels = new label_struct[100];

        public async Task<List<Error>> ConsultaInvCajasOnClick()
        {
            await ValidaCajaUnica(8, orden.Trim(), usuario.Trim(), ubicacion.Trim(), TipoOrden.Trim());
            if (InvProdCajas.Count() > 1) 
            {
                strMsg = "No existen Tarimas dentro de la Orden";
                //OpenDialogInvCajas();
            }

            return ErrorList;
        }

        public List<Cons_Inv_Prod_Cajas> InvProdCajas = new List<Cons_Inv_Prod_Cajas>();

        public async Task<List<Cons_Inv_Prod_Cajas>> ValidaCajaUnica(int opcion, string orden, string usuario, string ubicacion, string TipoOrden)
        {
            //StoreProcedure sp_Consultas, parametros: opcion 8
            var response = await HttpClient.GetFromJsonAsync<List<Cons_Inv_Prod_Cajas>>($"CajasInventario/Inv_Prod_Cajas/{opcion}/{orden}/{usuario}/{ubicacion}/{TipoOrden}");
            InvProdCajas = response.ToList();
            Console.WriteLine("La lista tiene " + InvProdCajas.Count());
            //Console.WriteLine("La lista tiene " + InvProdCajas);
            return InvProdCajas;
        }

        
        public List<Station> StationList = new List<Station>();
        public Guid StationId;

        public async Task<List<Station>> GetStation()
        {
            var stationName = await HttpClient.GetStringAsync("api/AppSettings/StationName");
            var response = await HttpClient.GetFromJsonAsync<List<Station>>($"ObtieneStation/Station/{stationName}");
            StationList = response.ToList();

            foreach (var Index in StationList)
            {
                StationId = Index.Id;                
            }

            return StationList;
        }
        
        public async Task ImprimirEtiquetas()
        {            
            //Inicializar LabelMatrix
            var isInitLabel = await apiLabelMatrix.IniciaLabelMatrix();
            Console.WriteLine((isInitLabel) ? "Ya inicialicé LabelMatrix" : "No se inicializó LabelMatrix");
           
            foreach (var Lista in InvProdCajas)
            {
                String producto = Lista.Producto.ToString();
                String lote = Lista.Lote_ND.ToString();
                String NumSerial = Lista.Lote_Prov.ToString();
                String cantidad = Lista.Cantidad.ToString();
                String fecha_expiracion = Lista.Fecha_Expiracion.ToString();

                // Aqui se arma la cadena                
                var labelIndex = 0;
                var labelMatrix = new LabelMatrix()
                {
                    Serial = producto.ToString(),//Descricion, peso(wgh), atributos (HAzmat) y Oum, lo obtenemos de la consulta a PROD_MSTR
                    Qr = cantidad.ToString() + lote.ToString() +
                         NumSerial.ToString() + //Obtener de los atributos del prod                         
                         fecha_expiracion.ToString(),
                    Order = "",
                    LotNumber = "",
                    PartCount = "",
                    StationId = StationId,
                    CreationDate = DateTime.Today,
                    LastModifiedBy = usuarioRowID
                };

                try
                {
                    //Bryan - TODO: LabelMatrixController con OData o API REST
                    var response = await HttpClient.PostAsJsonAsync<LabelMatrix>($"InsertaRegEtiqueta/LabelMatrix/", labelMatrix);
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"Success: {response.Headers.Location}");
                    }
                    else
                    {
                        Console.WriteLine($"Error: {response.StatusCode}. Please try again.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR API");
                    Console.WriteLine(ex.Message);
                }

                //var request= new LabelMatrixRequest()
                //{
                //    LabelIndex = labelIndex
                //};
                //await _labelMatrixClient.PrintAsync(request);
                ApiLabelMatrix apiLabelMatrix = new ApiLabelMatrix();
                await apiLabelMatrix.CreateLabel();
            }

            //WebRefProcessOrder.Service1 s1 = new WebRefProcessOrder.Service1();
            //WebRefProcessOrder.SMIResponse result = s1.PendingLabeltoSendPrinter(strLabels);
            //MessageBox.Show(result.MessageFriendly, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            //CloseDialogInvCajaValSelec();
            
            var isFinishedLabel = await apiLabelMatrix.FinalizaLabelMatrix();
            Console.WriteLine((isFinishedLabel) ? "Ya finalicé LabelMatrix" : "No se inicializó LabelMatrix");

            CloseDialogInsCaja();
        }
      
        public void SelectionChangedEventCajas(object row)
        {
            if (row == null)
            {
                _currentSelectedTask = "";
            }
            else
            {
                //Obtengo los datos de la Caja Pendiente de la Orden de Entrada para la impresion de la etiqueta.                                
                RowID = $"{((Inv_Prod_Cajas)row).RowId}";
                producto = $"{((Inv_Prod_Cajas)row).Producto}";
            }
            this.StateHasChanged();
            //CloseDialog();
        }

        public void OpenDialogNoExisteInvCajas()
        {
            dialogNoExisteInvCajas = true;
        }

        public void CloseDialogNoExisteInvCajas()
        {
            dialogNoExisteInvCajas = false;
        }
        public void OpenDialogInvCajas()
        {
            dialogInvCaja = true;
        }

        public void CloseDialogInvCajas()
        {
            dialogInvCaja = false;
        }

        public void PrintDialogInvCajas()
        {
            dialogInvCajaPrint = true;
        }

        public void PrintCloseDialogInvCajas()
        {
            dialogInvCajaPrint = false;
        }

        public void DialogInvCajaValSelec()
        {
            dialogInvCajaValSelec = true;
        }
        public void CloseDialogInvCajaValSelec()
        {
            dialogInvCajaValSelec = false;
        }
        public void DialogInvCajasSelecPrintSi()
        {
            dialogInvCajaSelecPrintSi = true;
        }
        public void CloseDialogInvCajasSelecPrintSi()
        {
            dialogInvCajaSelecPrintSi = false;
        }

        void SortDataInv(MatSortChangedEvent sort)
        {
            InvProdCajas = InvProdCajas.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<VesuviusApp.Shared.Models.Cons_Inv_Prod_Cajas>
                    comparison = null;
                switch (sort.SortId)
                {
                    case "Linea_Num":
                        comparison = (s1, s2) => s1.Linea_Num.CompareTo(s2.Linea_Num);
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

        ///// Rutinas de TextChange Producto

        bool dialogIsOpenDesc = false; //Dialogo de Descripcion de Producto
        public List<ProdDesc> ProdDescList = new List<ProdDesc>();
        public async Task<List<ProdDesc>> ConsultaDescripProdOnClick(String producto)
        {
            if (string.IsNullOrEmpty(producto)) { return null; }
            if (producto.Length < 5) { return null; }
            var response = await HttpClient.GetFromJsonAsync<List<ProdDesc>>($"ProductoDescripcion/Prod_Mstr/{producto}");
            ProdDescList = response.ToList();
            Console.WriteLine("La lista tiene" + ProdDescList.Count());

            if (ProdDescList.Count() > 0)
            {
                descripcion = ProdDescList.FirstOrDefault().Descripcion;
                Attributo1 = ProdDescList.FirstOrDefault().Attributo1;
            }
            return ProdDescList;
        }

        public void OpenDialogDesc()
        {
            dialogIsOpenDesc = true;
        }

        public void CloseDialogDesc()
        {
            dialogIsOpenDesc = false;
        }

        ///// Rutinas de TextChange Lote - Numero Serial

        public List<BuscaLoteProv> BuscaLoteProvList = new List<BuscaLoteProv>();
        public async Task<List<Error>> CreacionNumSerial()
        {
            string NumSerial = "";
            string Consecutivo = "", FechaSerial = "";

            if (string.IsNullOrEmpty(Lote)) { return null; }
            if (Lote.Length < 5) { return null; }

            DateTime Fecha = DateTime.Today;
            string Fecha1 = objFormat.FormatFecha8Digitos(Fecha);

            var response = await HttpClient.GetFromJsonAsync<List<BuscaLoteProv>>($"ConsultaLote2/Inv_Prod_Cajas/{Fecha1}");
            BuscaLoteProvList = response.ToList();

            if (BuscaLoteProvList.Count.Equals(0))
            {
                NumSerial = Convert.ToString(Fecha1) + "00";
            }
            else
            {
                //var mayor = BuscaLoteProvList.Max(x => x.Lote_Prov);
                //var menor = BuscaLoteProvList.Min(x => x.Lote_Prov);
                NumSerial = BuscaLoteProvList.Max(x => x.Lote_Prov);
                FechaSerial = NumSerial.Substring(0, 8);
                if (FechaSerial == Fecha1)
                {
                    Consecutivo = Convert.ToString(Convert.ToInt32(NumSerial.Substring(8, 2)) + 1);
                    //Consecutivo = ((Convert.ToString(Consecutivo).Length == 1) ? "00" + Convert.ToString(Consecutivo) : (Convert.ToString(Consecutivo).Length == 2) ? "0" + Convert.ToString(Consecutivo) : Convert.ToString(Consecutivo));
                    Consecutivo = ((Convert.ToString(Consecutivo).Length == 1) ? "0" + Convert.ToString(Consecutivo) : Convert.ToString(Consecutivo));
                    NumSerial = Convert.ToString(Fecha1) + Consecutivo;
                }

                //foreach (var Lista in BuscaLoteProvList)
                //{
                //    NumSerial = Lista.Lote_Prov;
                //    FechaSerial = NumSerial.Substring(0, 8);
                //    if (FechaSerial == Fecha1)
                //    {
                //        Consecutivo = Convert.ToString(Convert.ToInt32(NumSerial.Substring(8, 3)) + 1);
                //        Consecutivo = ((Convert.ToString(Consecutivo).Length == 1) ? "00" + Convert.ToString(Consecutivo) : (Convert.ToString(Consecutivo).Length == 2) ? "0" + Convert.ToString(Consecutivo) :Convert.ToString(Consecutivo));
                //        NumSerial = Convert.ToString(Fecha1) + Consecutivo;
                //        break;                        
                //    }
                //}
            }
            LoteProv = NumSerial;
            return ErrorList;
        }


        ///// Rutinas de Boton Aceptar y crear la caja

        bool dialogIsOpenRepCajas = false; //Dialogo de Repeticion de Cajas
        bool dialogIsOpenRepCajasNum = false; //Dialogo de Cantidad numerica de Repeticion de Cajas
        bool dialogIsOpenRepCajasNoNegativo = false; //Dialogo de Cantidad > 0 de Repeticion de Cajas
        bool dialogIsOpenCajasAgregadas = false; //Dialogo de Cajas Agregadas
        bool dialogIsOpenCajasError = false; //Dialogo de Cajas con Error al insertarse
        bool dialogIsOpenUbi = false; //Dialogo de Valida Ubicacion
        bool dialogIsOpenLote = false; //Dialogo de Valida Lote
        bool dialogIsOpenLoteProv = false; //Dialogo de Valida Lote Prov
        bool dialogIsOpenCant = false; //Dialogo de Valida Cantidad
        bool dialogIsOpenOrdUnica = false; //Dialogo de Valida la Orden
        bool dialogIsOpenInsCaja = false; //Dialogo de Inserta Caja 
        bool dialogIsOpenTotUbi = false; //Dialogo de Ubi Secundarias
        bool dialogIsOpenValUbi = false; //Dialogo de Valida Ubi
        bool dialogIsOpenValNumPz = false; //Dialogo de Valida Num Pz
        bool dialogIsOpenValCantLin = false; //Dialogo de Valida Cantidad de Lineas
        bool dialogIsOpenFecha = false; //Dialogo de Valida Fecha
        bool dialogIsOpenErrorSec = false; //Dialogo de Valida Secuencia
        bool dialogInvCaja = false; //Dialogo del Inventario por caja
        bool dialogNoExisteInvCajas = false; //Dialogo No Existe el Inventario por caja

        public List<Error> InvProdCajasError = new List<Error>();
        public List<ErrorCC> InvProdCajasErrorCC = new List<ErrorCC>();
        public List<ErrorSecuencia> ErrorSecuenciaList = new List<ErrorSecuencia>();
        public List<TotUbi> TotUbiList = new List<TotUbi>();
        public List<ValUbi> ValUbiList = new List<ValUbi>();
        public List<OC_CabUsuario> OC_CabUsuarioList = new List<OC_CabUsuario>();
        public List<Error> ErrorList = new List<Error>();

        public List<Error> InvProdCajasErrorIns = new List<Error>();

        DateTime? FecEmbExp = DateTime.Today;
        //DateTime FecEmbExp;
        bool Errores = true;
        string TipoOrden = "CS";//Tipo de la cabecera de una orden.

        public async Task Aceptar()
        {
            await ValidaRegistro();
            if (Errores == true)
            {
                await InsertaCajaPT_SP();
                if (ErrorNum.Equals(0))
                {
                    ErrorMsg = "Alta de Tarima correcta";
                    
                    ubicacion = "";
                    producto = "";
                    descripcion = "";
                    Lote = "";
                    LoteProv = "";
                    cantidad = 0;

                    //FecEmbExp = DateTime.Today;
                    
                }
                OpenDialogInsCaja();

                StateHasChanged();
                //if (InvProdCajasError.Count() > 0)
                //{
                //    await ValidaExisteSecuencia(producto.Trim());
                //    if (ErrorNum == 0)
                //    {
                //        string[] Key = gl_ArrayKeysCajas.Split('@');
                //    }
                //}
            }
        }



        public async Task<List<Error>> ValidaRegistro()
        {
            if (ubicacion.Trim().Equals(""))
            {
                OpenDialogValidaUbi();
                Errores = false;
                return null;
            }

            if (producto.Trim().Equals(""))
            {
                OpenDialogUbi2();
                Errores = false;
                return null;
            }

            if (Lote.Trim().Equals(""))
            {
                OpenDialogValidaLote();
                Errores = false;
                return null;
            }

            if (LoteProv.Trim().Equals(""))
            {
                OpenDialogValidaLoteProv();
                Errores = false;
                return null;
            }

            if (cantidad.ToString().Equals(""))
            {
                OpenDialogValidaCant();
                Errores = false;
                return null;
            }

            if (!objFormat.EsNumerico(cantidad.ToString()))
            {
                OpenDialogValidaCant();
                Errores = false;
                return null;
            }

            if (Convert.ToInt32(cantidad) <= 0)
            {
                OpenDialogValidaCant();
                Errores = false;
                return null;
            }

            //await ValidaUbicacionSecundaria(ubicacion.ToString());
            //if (TotUbiList.Count <= 0)
            //{
            //    OpenDialogTotUbi();
            //    Errores = false;
            //    return null;
            //}

            await ValidaUbicacion(ubicacion.Trim());
            if (ValUbiList.Count <= 0)
            {
                OpenDialogValUbi();
                Errores = false;
                return null;
            }

            string UserName = "";

            await ValidaOrdenUnica(orden, usuario);
            if (OC_CabUsuarioList.Count > 0)
            {
                foreach (var Lista in OC_CabUsuarioList)
                {
                    UserName = Lista.Vend_Num;
                }
                OpenDialogOrdUnica();
                Errores = false;
                return null;
            }
            else
            {
                await CargaOrdPT(TipoOrden.Trim());
            }

            await ValidaCajaUnica(8, orden.Trim(), usuario.Trim(), ubicacion.Trim(), TipoOrden.Trim());
            if (InvProdCajas.Count() <= 0)
            {  //Creo que esta funcion no sera requerida, revisar posteriormente.
               //              Errores = false;
               //                return null;
            }

            await ValidaCantidadLinea(producto, orden);
            if (ValCantLineaList.Count <= 0)
            {
                OpenDialogValCantLin();
                OpenDialogValNumPz();
                Errores = false;
                return null;
                //if (nResultError == 1)
                //{
                //    //sbProceso.Text = "El producto no fue localizado en la orden";
                //    return null;
                //}
                //else if (nResultError == -1)
                //{
                //    string strMsg = "La cantidad de piezas supera la cantidad de piezas restantes de la orden, deseas continuar?";


                //    //if (DialogResult.No == MessageBox.Show(strMsg, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                //    //{
                //    //    return false;
                //    //}
                //}
            }

            //if (lblAttr.Text == "Attr: 1" || lblAttr.Text == "Attr: 2")
            //{
            if (!FecEmbExp.HasValue)
            {
                OpenDialogFecha();
                Errores = false;
                return null;
            }
            if (FecEmbExp.ToString().Trim().Equals(""))
            {
                OpenDialogFecha();
                Errores = false;
                return null;
            }

            //if (!objFormat.ValidaFecha(FecEmbExp.ToShortDateString()))
            //{

            //    Errores = false;
            //    return null;
            //}
            //}
            Errores = true;
            return ErrorList;
        }

        public async Task<List<Error>> InsertaCajaPT_SP()
        {
            long Folio = -1;

            gl_ArrayKeysCajas = "";
            gl_ArrayKeysCajas = gl_ArrayKeysCajas.PadRight(250);

            InsertaCajas InsertaCajas = new InsertaCajas();
            InsertaCajas.orden = orden;
            InsertaCajas.Producto = producto;
            InsertaCajas.ubicacion = ubicacion;
            InsertaCajas.Lote = Lote;
            InsertaCajas.LoteProv = LoteProv;
            InsertaCajas.Cantidad = cantidad;
            InsertaCajas.FechaExp = objFormat.FormatFecha((DateTime)FecEmbExp);
            InsertaCajas.Usuario = usuario;
            InsertaCajas.folio = Folio;
            InsertaCajas.KeysCajas = gl_ArrayKeysCajas;
            InsertaCajas.Cliente = "Vesu";

            var response = await HttpClient.PostAsJsonAsync<InsertaCajas>($"InsertaCajas/Inv_Prod_Cajas/", InsertaCajas);
            ErrorList = await response.Content.ReadFromJsonAsync<List<Error>>();
            Console.WriteLine("La lista tiene " + ErrorList.Count());
            foreach (var index in ErrorList)
            {
                //ErrorNum = Convert.ToInt32(index.ERROR_NUMBER);
                ErrorNum = index.ERROR_NUMBER;
                ErrorMsg = index.ERROR_MESSAGE;
            }
            return ErrorList;
        }
        public async Task<List<ErrorSecuencia>> ValidaExisteSecuencia(string Producto)
        {
            var response = await HttpClient.GetFromJsonAsync<List<ErrorSecuencia>>($"Secuencia/Lectura_QR//{producto.Trim()}");
            ErrorSecuenciaList = response.ToList();
            Console.WriteLine("La lista tiene " + InvProdCajasError.Count());
            OpenDialogErrorSec();
            return ErrorSecuenciaList;
        }

        public async Task<List<TotUbi>> ValidaUbicacionSecundaria(string Ubicacion)
        {
            var response = await HttpClient.GetFromJsonAsync<List<TotUbi>>($"ValidaUbiSecundaria/Ubi_Mstr/{ubicacion.Trim()}");
            TotUbiList = response.ToList();
            Console.WriteLine("La lista tiene " + TotUbiList.Count());
            return TotUbiList;
        }

        public List<Error> ValUbiError = new List<Error>();
        public async Task<List<ValUbi>> ValidaUbicacion(string ubicacion)
        {
            var response = await HttpClient.GetFromJsonAsync<List<ValUbi>>($"ValidaUbi/Ubi_Mstr/{ubicacion.Trim()}");
            ValUbiList = response.ToList();
            Console.WriteLine("La lista tiene " + ValUbiList.Count());
            return ValUbiList;
        }

        public async Task<List<OC_CabUsuario>> ValidaOrdenUnica(string orden, string usuario)
        {
            var response = await HttpClient.GetFromJsonAsync<List<OC_CabUsuario>>($"ValidaOrdUnica/OC_Cab/{orden.Trim()}/{usuario.Trim()}");
            OC_CabUsuarioList = response.ToList();
            Console.WriteLine("La lista tiene " + OC_CabUsuarioList.Count());
            return OC_CabUsuarioList;
        }

        public List<NumOC_Cab> NumOC_CabList = new List<NumOC_Cab>();
        public async Task<List<NumOC_Cab>> CargaOrdPT(string TipoOrden)
        {
            var response = await HttpClient.GetFromJsonAsync<List<NumOC_Cab>>($"CargaOrdPT/OC_Cab/{TipoOrden.Trim()}");
            NumOC_CabList = response.ToList();
            Console.WriteLine("La lista tiene " + NumOC_CabList.Count());
            return NumOC_CabList;
        }

        public List<ValCantLinea> ValCantLineaList = new List<ValCantLinea>();
        public async Task<List<ValCantLinea>> ValidaCantidadLinea(string producto, string orden)
        {
            var response = await HttpClient.GetFromJsonAsync<List<ValCantLinea>>($"ValidaCantidadLinea/OC_Detalle/{producto.Trim()}/{orden.Trim()}");
            ValCantLineaList = response.ToList();
            Console.WriteLine("La lista tiene " + ValCantLineaList.Count());
            return ValCantLineaList;
        }

        public void CloseDialogRepCajas()
        {
            dialogIsOpenRepCajas = false;
        }

        public void CloseDialogRepCajasNum()
        {
            dialogIsOpenRepCajasNum = false;
        }

        public void CloseDialogRepCajasNoNegativo()
        {
            dialogIsOpenRepCajasNoNegativo = false;
        }

        public void CloseDialogCajasError()
        {
            dialogIsOpenCajasError = false;
        }

        public void OpenDialogValidaUbi()
        {
            dialogIsOpenUbi = true;
        }

        public void CloseDialogValidaUbi()
        {
            dialogIsOpenUbi = false;
        }
        public void OpenDialogValidaLote()
        {
            dialogIsOpenLote = true;
        }

        public void CloseDialogValidaLote()
        {
            dialogIsOpenLote = false;
        }

        public void OpenDialogValidaLoteProv()
        {
            dialogIsOpenLoteProv = true;
        }

        public void CloseDialogValidaLoteProv()
        {
            dialogIsOpenLoteProv = false;
        }

        public void OpenDialogValidaCant()
        {
            dialogIsOpenCant = true;
        }

        public void CloseDialogValidaCant()
        {
            dialogIsOpenCant = false;
        }

        public void OpenDialogOrdUnica()
        {
            dialogIsOpenOrdUnica = true;
        }

        public void CloseDialogOrdUnica()
        {
            dialogIsOpenOrdUnica = false;
        }

        public void OpenDialogInsCaja()
        {
            dialogIsOpenInsCaja = true;
        }

        public void CloseDialogInsCaja()
        {
            //orden = "";
            dialogIsOpenInsCaja = false;
        }
        
        public void CloseDialogTotUbi()
        {
            dialogIsOpenTotUbi = false;
        }

        public void OpenDialogValUbi()
        {
            dialogIsOpenValUbi = true;
        }

        public void CloseDialogValUbi()
        {
            dialogIsOpenValUbi = false;
        }

        public void OpenDialogValNumPz()
        {
            dialogIsOpenValNumPz = true;
        }

        public void CloseDialogValNumPz()
        {
            dialogIsOpenValNumPz = false;
        }

        public void OpenDialogValCantLin()
        {
            dialogIsOpenValCantLin = true;
        }

        public void CloseDialogValCantLin()
        {
            dialogIsOpenValCantLin = false;
        }

        public void OpenDialogFecha()
        {
            dialogIsOpenFecha = true;
        }

        public void CloseDialogFecha()
        {
            dialogIsOpenFecha = false;
        }

        public void OpenDialogErrorSec()
        {
            dialogIsOpenErrorSec = true;
        }

        public void CloseDialogErrorSec()
        {
            dialogIsOpenErrorSec = false;
        }

        ///// Rutinas de Boton Cerrar Pallet
        
        bool dialogIsOpenOrden = false; //Dialogo de Orden
        bool dialogIsOpenCajPendPallet = false; //Dialogo de Cajas pendientes en Pallet 
        bool dialogIsOpenCierraPallet = false; //Dialogo de Cierra Pallet 
        bool dialogIsOpenPalletsEtiqueta = false; //Dialogo de Pallet Etiquetas

        public bool NoCerrarPallet = true;
     
        public void CloseDialogOrden()
        {
            dialogIsOpenOrden = false;
        }
       
        public void CloseDialogCajPendPallet()
        {
            dialogIsOpenCajPendPallet = false;
        }
       
        public void AceptaDialogCierraPallet()
        {
            NoCerrarPallet = true;
            dialogIsOpenCierraPallet = false;
        }

        public void CloseDialogCierraPallet()
        {
            NoCerrarPallet = false;
            dialogIsOpenCierraPallet = false;
        }
     
        public void CloseDialogPalletsEtiqueta()
        {
            dialogIsOpenPalletsEtiqueta = false;
        }
        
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
                //ErrorNum = Convert.ToInt32(index.ERROR_NUMBER);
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

        string nErrorMsg = "";
        short nErrorNum = 0;

        public async Task CerrarOrden()
        {
            if (string.IsNullOrEmpty(orden)) return;
            await ValidaOrdenCompleta();
            if (nLinIncompletas > 0)
            {                
                if (nPzasOrden != nPzasProcesadas)
                {
                    ErrorMsg = "Las Lineas estan incompletas o superan la cantidad solicitada, deseas cerrar la Orden? " +
                               "Pzas de la Orden: " + nPzasOrden.ToString() + " Pzas Procesadas: " + nPzasProcesadas.ToString();
                }               
                //ErrorMsg = "No hay Tarimas por cerrar...";
                //OpenDialogCierraOrden();
            }
            else
            {
                ErrorMsg = "Las Lineas completas, deseas cerrar la Orden? ";
            }              
            OpenDialogOrdComp();
            //else
            //{
            //    if(nPzasOrden != nPzasProcesadas)
            //    {
            //        ErrorMsg = "Las Lineas estan incompletas o superan la cantidad solicitada, deseas cerrar la Orden? " +
            //                   "Pzas de la Orden: " + nPzasOrden.ToString() + " Pzas Procesadas: " + nPzasProcesadas.ToString();
            //    }                
            //    OpenDialogOrdComp();
            //}

            await CargaOrdPT(TipoOrden.Trim());
            StateHasChanged();
        }

        public async Task CerrarPalletOrden()
        {
            await InsertaPallet_SP();
            if (ErrorNum.Equals(0))
            {
                await CierraOrden_SP();
                if (ErrorNum.Equals(0))
                {
                    await GeneraPutAwait();
                    orden = "";
                }
            }
        }
               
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

            //ErrorList = await response.Content.ReadFromJsonAsync<List<Error>>();
            //Console.WriteLine("La lista tiene " + ErrorList.Count());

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
                ErrorMsg = "Orden Cerrada...";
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


        //// Conexion a imprimir las etiquetas de las tarimas.
        //public async Task PrintReportBoxDiffLabel()
        //{
        //    var diffCount = (RepackStateMachine.RepackState.PartCountInBox ?? 0) - (RepackStateMachine.RepackState.PartTotalInBox ?? 0);
        //    var labelIndex = 1;
        //    var labelMatrix = new LabelMatrix()
        //    {
        //        Serial = RepackStateMachine.RepackState.CurrentPart?.Number.ToString(),
        //        Order = RepackStateMachine.RepackState.CurrentLotOrder?.Id.ToString(),
        //        LotNumber = RepackStateMachine.RepackState.CurrentLotNumber?.ToString(),
        //        PartCount = RepackStateMachine.RepackState.PartCountInBox?.ToString(),
        //        Qr = diffCount.ToString("+#;-#;0"), //DIFERENCIA
        //    };
        //    try
        //    {
        //        //Bryan - TODO: LabelMatrixController con OData o API REST
        //        var response = await HttpClient.PostAsJsonAsync<LabelMatrix>($"api/LabelMatrix/", labelMatrix);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            Console.WriteLine($"Success: {response.Headers.Location}");
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Error: {response.StatusCode}. Please try again.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("ERROR API");
        //        Console.WriteLine(ex.Message);
        //    }

        //    var request = new LabelMatrixRequest()
        //    {
        //        LabelIndex = labelIndex
        //    };
        //    //await _labelMatrixClient.PrintAsync(request);
        //    ApiLabelMatrix apiLabelMatrix = new ApiLabelMatrix();
        //    await apiLabelMatrix.CreateLabel_ReportDiff();
        //}

        //public async Task PrintEndLotLabel()
        //{
        //    var diffCount = (RepackStateMachine.RepackState.CurrentPartTotalInLot) - (RepackStateMachine.RepackState.PartCountInLot);
        //    var labelIndex = 2;
        //    var labelMatrix = new LabelMatrix()
        //    {
        //        Serial = RepackStateMachine.RepackState.CurrentPart?.Number.ToString(),
        //        Order = RepackStateMachine.RepackState.CurrentLotOrder?.Id.ToString(),
        //        LotNumber = RepackStateMachine.RepackState.CurrentLotNumber?.ToString(),
        //        PartCount = diffCount.ToString(), //RESTANTES
        //        Qr = "",
        //    };
        //    try
        //    {
        //        //Bryan - TODO: LabelMatrixController con OData o API REST
        //        var response = await HttpClient.PostAsJsonAsync<LabelMatrix>($"api/LabelMatrix/", labelMatrix);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            Console.WriteLine($"Success: {response.Headers.Location}");
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Error: {response.StatusCode}. Please try again.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("ERROR API");
        //        Console.WriteLine(ex.Message);
        //    }

        //    var request = new LabelMatrixRequest()
        //    {
        //        LabelIndex = labelIndex
        //    };
        //    //await _labelMatrixClient.PrintAsync(request);
        //    ApiLabelMatrix apiLabelMatrix = new ApiLabelMatrix();
        //    await apiLabelMatrix.CreateLabel_LotDiff();
        //}

        //public async Task PrintBoxLabel()
        //{
            ////var labelIndex = 0;
            ////var labelMatrix = new LabelMatrix()
            ////{
            ////    Serial = ls_labels[i].Product.ToString(),
            ////    Order = RepackStateMachine.RepackState.CurrentBoxOrder?.Id.ToString(),
            ////    LotNumber = RepackStateMachine.RepackState.CurrentLotNumber?.ToString(),
            ////    PartCount = RepackStateMachine.RepackState.PartCountInBox?.ToString(),
            ////    Qr = "P" + RepackStateMachine.RepackState.CurrentPart?.Number +
            ////    "Q" + RepackStateMachine.RepackState.PartCountInBox +
            ////    "L" + RepackStateMachine.RepackState.CurrentLotNumber +
            ////    "B" + RepackStateMachine.RepackState.CurrentBox?.Number +
            ////    "O" + RepackStateMachine.RepackState.CurrentLotOrder?.Id.ToString(),
            ////};
            ////try
            ////{
            ////    //Bryan - TODO: LabelMatrixController con OData o API REST
            ////    var response = await HttpClient.PostAsJsonAsync<LabelMatrix>($"api/LabelMatrix/", labelMatrix);
            ////    if (response.IsSuccessStatusCode)
            ////    {
            ////        Console.WriteLine($"Success: {response.Headers.Location}");
            ////    }
            ////    else
            ////    {
            ////        Console.WriteLine($"Error: {response.StatusCode}. Please try again.");
            ////    }
            ////}
            ////catch (Exception ex)
            ////{
            ////    Console.WriteLine("ERROR API");
            ////    Console.WriteLine(ex.Message);
            ////}

            //var request = new LabelMatrixRequest()
            //{
            //    LabelIndex = labelIndex
            //};
            ////await _labelMatrixClient.PrintAsync(request);
            //ApiLabelMatrix apiLabelMatrix = new ApiLabelMatrix();
            //await apiLabelMatrix.CreateLabel_BoxOrder();
        //}
    }
}