using MatBlazor;
using Microsoft.AspNetCore.Components;
using MudBlazor;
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
    public partial class EjecutaCC
    {
        [Inject] HttpClient HttpClient { get; set; }
        [Inject] ApiSession ApiSession { get; set; }


        //bool showView = true;

        bool dialogIsOpen = false;
        bool insertaConteoDialogIsOpen = false;
        public string tarea;
        public List<ConteoCiclico> ConteoList = new List<ConteoCiclico>();
        public List<ValidaConteoCiclico> ValidaConteoList = new List<ValidaConteoCiclico>();
        public List<TareaCC> DetalleList = new List<TareaCC>();
        public ConteoPaquete DetalleConteoPaquete = new ConteoPaquete();

        public List<ErrorCC> ConteoError = new List<ErrorCC>();


        public bool IsLoading { get; set; }
        
        public string ubicacion = "", ErrorMsg = "";
        public string tipoCC, codigoConteo;
        public int conteoId;
        private string _currentSelectedTask;
        private string _currentConteoSelected;
        public int glIdConteo;
        public int glIdTipo;
        public String glNombreConteo;
        public String glIdTipoDesc;
        public String glUbicacionBase;
        public String glProductoBase;
        public String glLoteBase;
        public int glPaqueteID;
        public int glCantidadPaquete;
        public bool glEstado;

        clsFormat objFormat = new clsFormat();

        //int gl_Desconexion = 0;

        int Cantidad;
        string Ubic = "", Prod = "", LoteND = "";

        string usuario = "";
        Guid usuarioId = Guid.Empty;

        MudTextField<int> CantidadText;
        protected override async Task OnInitializedAsync()
        {
            IsLoading = true;
            var result = await ApiSession.GetUser();
            usuario = result.Value.UserName;
            usuarioId = result.Value.Id;
            await ConsultaConteos();
            IsLoading = false;
        }
        private string GetRowClass(TareaCC context)
        {
            return context.EstadoId == 1 ? $"background:{MudBlazor.Colors.Green.Lighten3};"
                 : context.EstadoId == 2 ? $"background:{MudBlazor.Colors.Yellow.Lighten3};"
                 : $"background:{MudBlazor.Colors.Red.Lighten3};";
        }
        public async Task ConsultaConteos()
        {
            if (!usuario.Trim().Equals(""))
            {
                await Conteos();
                StateHasChanged();
            }
        }
        public async Task<List<OC_Detalle>> Conteos()
        {
            //StoreProcedure sp_Consultas, parametros: opcion 3, OC_NUM Numero de Orden (Nombre anterior CargarDetalle_SP)        
            var response = await HttpClient.GetFromJsonAsync<List<ValidaConteoCiclico>>($"Conteos/EjecutaCC/{usuario}");
            ValidaConteoList = response.ToList();
            //Console.WriteLine("La lista tiene" + DetalleList.Count());
            return null;
        }
        public async void ConteosSelectionChangedEvent(object row)
        {
            IsLoading = true;
            if (row == null)
            {
                _currentConteoSelected = "";
            }
            else
            {
                //Obtengo los datos de la tarea para el conteo cíclico seleccionado
                codigoConteo = $"{((ConteoCiclico)row).CodigoConteo}";
//                tipoCC = $"{((ConteoCiclico)row).idTipoCC}";
                conteoId = ((ConteoCiclico)row).ConteoId;
            }
            //Al seleccionar un renglón de la tabla, se manda a llamar la rutina para llenar la tabla
            await DetalleTareaCC();
            IsLoading = false;
            //this.StateHasChanged();
        }

        //public async Task ConsultaDetalleOnClick()
        //{
        //    if (!orden.Trim().Equals(""))
        //    {
        //        await DetalleTareaCC();
        //        OpenDialog();
        //        StateHasChanged();
        //    }
        //}
        public async Task<List<TareaCC>> DetalleTareaCC()
        {
            //StoreProcedure sp_Consultas, parametros: opcion 3, OC_NUM Numero de Orden (Nombre anterior CargarDetalle_SP)        
            var response = await HttpClient.GetFromJsonAsync<List<TareaCC>>($"Tarea/EjecutaCC/{conteoId}/{int.Parse(tipoCC)}/{usuario}");
            DetalleList = response.ToList();
            //Console.WriteLine("La lista tiene" + DetalleList.Count());
            return null;
        }
        public void OpenDialog()
        {
            dialogIsOpen = true;
        }
        public void CloseDialog()
        {
            dialogIsOpen = false;
        }
        public void OpenErrorDialog()
        {
            insertaConteoDialogIsOpen = true;
        }
        public void CloseErrorDialog()
        {
            insertaConteoDialogIsOpen = false;
        }
        public async void SelectionChangedEvent(object row)
        {
            if (row == null)
            {
                _currentSelectedTask = "";
            }
            else
            {
                glEstado = ((TareaCC)row).EstadoId == 3;
                //Obtener ubicacion, producto, lote para obtener la cantidad y el id del paquete
                glUbicacionBase = ((TareaCC)row).Ubicacion;
                glProductoBase = ((TareaCC)row).Producto;
                glLoteBase = ((TareaCC)row).Lote;
                await DetalleConteoPqte();
                if (DetalleConteoPaquete != null)
                {
                    Cantidad = DetalleConteoPaquete.Cantidad;
                    glPaqueteID = DetalleConteoPaquete.PaqueteId;
                }
                else
                {
                    Cantidad = 0;
                    glPaqueteID = 0;
                }
            }
            OpenDialog();
            //StateHasChanged();
        }

        public async Task<ConteoPaquete> DetalleConteoPqte()
        {
            //StoreProcedure sp_Consultas, parametros: opcion 3, OC_NUM Numero de Orden (Nombre anterior CargarDetalle_SP)        
            var response = await HttpClient.GetFromJsonAsync<List<ConteoPaquete>>($"DetalleConteoPaquete/EjecutaCC/{conteoId}/{glUbicacionBase}/{glProductoBase}/{glLoteBase}/{int.Parse(tipoCC)}");
            DetalleConteoPaquete = response.FirstOrDefault();
            //Console.WriteLine("La lista tiene" + DetalleList.Count());
            return null;
        }

        void SortDataCC(MatSortChangedEvent sort)
        {
            ConteoList = ConteoList.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<ConteoCiclico>
                    comparison = null;
                switch (sort.SortId)
                {
                    case "CodigoConteo":
                        comparison = (s1, s2) => s1.CodigoConteo.CompareTo(s2.CodigoConteo);
                        break;
                    case "Estado":
                        comparison = (s1, s2) => s1.EstadoId.CompareTo(s2.EstadoId);
                        break;
                    case "Creacion":
                        comparison = (s1, s2) => s1.FechaDeCreacion.CompareTo(s2.FechaDeCreacion);
                        break;
                    case "Modificación":
                        comparison = (s1, s2) => s1.FechaDeModificacion.CompareTo(s2.FechaDeModificacion);
                        break;

                }
                if (comparison != null)
                {
                    if (sort.Direction == MatSortDirection.Desc)
                    {
                        ConteoList.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        ConteoList.Sort(comparison);
                    }
                }
            }
        }
        void SortDataDetOrd(MatSortChangedEvent sort)
        {
            ConteoList = ConteoList.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<ConteoCiclico>
                    comparison = null;
                switch (sort.SortId)
                {
                    case "CodigoConteo":
                        comparison = (s1, s2) => s1.CodigoConteo.CompareTo(s2.CodigoConteo);
                        break;
                }
                if (comparison != null)
                {
                    if (sort.Direction == MatSortDirection.Desc)
                    {
                        ConteoList.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        ConteoList.Sort(comparison);
                    }
                }
            }
        }
        void SortConteoPaquete(MatSortChangedEvent sort)
        {
            //DetalleConteoPaqueteList = DetalleConteoPaqueteList.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<ConteoCiclico>
                    comparison = null;
                switch (sort.SortId)
                {
                    case "CodigoConteo":
                        comparison = (s1, s2) => s1.CodigoConteo.CompareTo(s2.CodigoConteo);
                        break;
                    case "Estado":
                        comparison = (s1, s2) => s1.EstadoId.CompareTo(s2.EstadoId);
                        break;
                    case "Creacion":
                        comparison = (s1, s2) => s1.FechaDeCreacion.CompareTo(s2.FechaDeCreacion);
                        break;
                    case "Modificación":
                        comparison = (s1, s2) => s1.FechaDeModificacion.CompareTo(s2.FechaDeModificacion);
                        break;

                }
                if (comparison != null)
                {
                    if (sort.Direction == MatSortDirection.Desc)
                    {
                        ConteoList.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        ConteoList.Sort(comparison);
                    }
                }
            }
        }

        public async Task Contar()
        {
            IsLoading = true;
            if (!IsValidConteoPaquete(out string message))
            {
                ConteoError.Clear();
                ConteoError.Add(new ErrorCC() { ERROR_MESSAGE = message });
                insertaConteoDialogIsOpen = true;
                IsLoading = false;
                return;
            }

            InsertaConteoPaquete insertaConteo = new()
            {
                Cantidad = Cantidad,
                Usuario = usuario,
                Lote = glLoteBase,
                Producto = glProductoBase,
                Ubicacion = glUbicacionBase,
                Tipo = int.Parse(tipoCC),
                ConteoID = conteoId
            };

            var response = await HttpClient.PostAsJsonAsync($"ValidarConteo/EjecutaCC/", insertaConteo);
            ConteoError = await response.Content.ReadFromJsonAsync<List<ErrorCC>>();

            if (ConteoError != null && ConteoError.Count > 0
                && !string.IsNullOrEmpty(ConteoError.First().ERROR_MESSAGE))
            {
                insertaConteoDialogIsOpen = true;
                IsLoading = false;
                return;
            }

            var response2 = await HttpClient.PostAsJsonAsync($"Contar/EjecutaCC/", insertaConteo);
            ConteoError = await response2.Content.ReadFromJsonAsync<List<ErrorCC>>();

            if (ConteoError != null && ConteoError.Count > 0
                && !string.IsNullOrEmpty(ConteoError.First().ERROR_MESSAGE))
            {
                insertaConteoDialogIsOpen = true;
                IsLoading = false;
                return;
            }

            IsLoading = false;
            CloseDialog();
        }

        private bool IsValidConteoPaquete(out string errorMessage)
        {
            errorMessage = "";
            if (glUbicacionBase.Trim().Equals(""))
            {
                errorMessage = "Favor de indicar la Ubicacion de la Caja";
                return false;
            }

            if (glProductoBase.Trim().Equals(""))
            {
                errorMessage = "Favor de indicar el Producto de la Caja";
                return false;
            }

            if (glLoteBase.Trim().Equals(""))
            {
                errorMessage = "Favor de indicar el Lote de la Caja";
                return false;
            }

            if (CantidadText.Text.Trim().Equals(""))
            {
                errorMessage = "Favor de indicar el cantidad de la Caja";
                CantidadText.FocusAsync();
                return false;
            }

            if (!objFormat.EsNumerico(CantidadText.Text.Trim()))
            {
                errorMessage = "La cantidad de piezas de la caja no es numerica";
                return false;
            }

            if (int.TryParse(CantidadText.Text.Trim(), out int cant))
            {
                if (cant <= 0 || Cantidad <= 0)
                {
                    errorMessage = "Favor de indicar un # mayor a Cero de Cantidad de Piezas";
                    CantidadText.FocusAsync();
                    return false;
                }
            }
            return true;
        }

        public async Task CerrarTareaConteo()
        {
            IsLoading = true;
            if (!IsValidConteoPaquete(out string message))
            {
                ConteoError.Clear();
                ConteoError.Add(new ErrorCC() { ERROR_MESSAGE = message.ToUpper() });
                insertaConteoDialogIsOpen = true;
                IsLoading = false;
                return;
            }

            InsertaConteoPaquete insertaConteo = new()
            {
                Cantidad = Cantidad,
                Usuario = usuario,
                Lote = glLoteBase,
                Producto = glProductoBase,
                Ubicacion = glUbicacionBase,
                Tipo = int.Parse(tipoCC),
                ConteoID = conteoId
            };

            var response = await HttpClient.PostAsJsonAsync($"ValidarCerrarTarea/EjecutaCC/{usuario}", insertaConteo);
            ConteoError = await response.Content.ReadFromJsonAsync<List<ErrorCC>>();

            if (ConteoError != null && ConteoError.Count > 0
                && !string.IsNullOrEmpty(ConteoError.First().ERROR_MESSAGE))
            {
                insertaConteoDialogIsOpen = true;
                IsLoading = false;
                return;
            }

            //var response2 = await HttpClient.PostAsJsonAsync($"CerrarTarea/EjecutaCC/", insertaConteo);
            //ConteoError = await response2.Content.ReadFromJsonAsync<List<ErrorCC>>();

            //if (ConteoError != null && ConteoError.Count > 0
            //    && !string.IsNullOrEmpty(ConteoError.First().ERROR_MESSAGE))
            //{
            //    insertaConteoDialogIsOpen = true;
            //    IsLoading = false;
            //    return;
            //}

            IsLoading = false;
            CloseDialog();
        }
        //public FrmEjecutaCC()
        //{
        //    InitializeComponent();
        //}


        //private void btnSalir_Click(object sender, EventArgs e)
        //{
        //    this.Close();
        //}

        //public void Cantidad_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (char.IsDigit(e.KeyChar))
        //    {
        //        e.Handled = false;
        //    }
        //    else if (char.IsControl(e.KeyChar))
        //    {
        //        e.Handled = false;
        //    }
        //    else if (char.IsPunctuation(e.KeyChar))
        //    {
        //        e.Handled = false;
        //    }
        //    else
        //    {
        //        e.Handled = true;
        //    }

        //    if (e.KeyChar == Convert.ToChar(Keys.Enter)) btnContar.Focus();

        //}


        //private void txtProd_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == Convert.ToChar(Keys.Enter)) txtUbic.Focus();
        //}

        //private void txtUbic_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == Convert.ToChar(Keys.Enter)) LoteND.Focus();
        //}

        //private void LoteND_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == Convert.ToChar(Keys.Enter)) Cantidad.Focus();
        //}

        //private void txtLoteProv_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == Convert.ToChar(Keys.Enter)) Cantidad.Focus();
        //}

        //private void txtContado_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == Convert.ToChar(Keys.Enter)) btnContar.Focus();
        //}

        //private void btnAceptar_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == Convert.ToChar(Keys.Enter)) btnSalir.Focus();
        //}

        //private void Aceptar()
        //{
        //    //string lcProducto = "";
        //    //string lcLote = "";
        //    //string lcUbicacion = "";
        //    //int lcCantidad = 0;

        //    if (ValidacionInternaContar())
        //    {
        //        if (ValidacionExternaContar())
        //        {
        //            bool PrimerRegistro = false;

        //            if (glCantidadPaquete.Equals(0))
        //            {
        //                if (CuentaRegistro())
        //                {
        //                    PrimerRegistro = true;
        //                    //sbProceso.Text = "Conteo Exitoso...";
        //                }
        //            }

        //            if (!glCantidadPaquete.Equals(objFormat.EsNumerico(Cantidad.ToString())) && !PrimerRegistro)
        //            {
        //                if (ActualizaPaquete())
        //                { //sbProceso.Text = "Actualización de Conteo Exitoso...";
        //                }
        //            }
        //        }

        //        //PreparaPantalla("Contado");
        //    }
        //}


        private bool ValidacionInternaContar()
        {
            bool nResult = true;

            if (Ubic.Trim().Equals(""))
            {
                //sbProceso.Text = "Favor de indicar la Ubicacion de la Caja";
                //Ubic.Focus();
                return false;
            }

            if (Prod.Trim().Equals(""))
            {
                //sbProceso.Text = "Favor de indicar el Producto de la Caja";
                //Prod.Focus();
                return false;
            }

            if (LoteND.Trim().Equals(""))
            {
                //sbProceso.Text = "Favor de indicar el Lote de la Caja";
                //LoteND.Focus();
                return false;
            }

            if (Cantidad.ToString().Equals(""))
            {
                //sbProceso.Text = "Favor de indicar el cantidad de la Caja";
                //Cantidad.Focus();
                return false;
            }

            if (!objFormat.EsNumerico(Cantidad.ToString()))
            {
                //sbProceso.Text = "La cantidad de piezas de la caja no es numerica";
                //Cantidad.Focus();
                return false;
            }

            if (Convert.ToInt32(Cantidad.ToString()) <= 0)
            {
                //sbProceso.Text = "Favor de indicar un # mayor a Cero de Cantidad de Piezas";
                //Cantidad.Focus();
                return false;
            }

            return nResult;
        }

        //private bool ValidacionExternaContar()
        //{
        //    bool nResult = false;
        //    if (objCnx.AbreConexionSinTMF())
        //    {
        //        if (objCnx.EjecutaConsultaSP("sp_ApliConteoCiclico"
        //            , new String[] { "@pOpcion", "@pConteoID", "@pUsuarioID"
        //                           , "@pProducto", "@pLote", "@pLote1", "@pUbicacion"
        //                           , "@pCantidad", "@pTipoId"
        //                           , "@pProductoBase", "@pLoteBase", "@pUbicacionBase" , "@pIdCliente" }
        //            , new object[] { 4, glIdConteo, objInicio.Usuario
        //                           , Prod, LoteND, "", Ubic
        //                           , int.Parse(Cantidad.ToString()) , glIdTipo
        //                           , glProductoBase, glLoteBase, glUbicacionBase, objInicio.IdCliente.Trim()}, ref gl_Desconexion))
        //        {
        //            while (objCnx.Rd.Read())
        //            {
        //                short nError_Inv = objCnx.getShort("ERROR_NUMBER");
        //                if (nError_Inv < 0)
        //                {
        //                    String strMsg = objCnx.getString("ERROR_MESSAGE");
        //                    //nResult = (DialogResult.Yes == MessageBox.Show(strMsg.Trim(), "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2));

        //                }
        //                else if (nError_Inv > 0)
        //                {
        //                    // sbProceso.Text = objCnx.getObject("ERROR_MESSAGE").ToString();
        //                    nResult = false;
        //                }
        //                else
        //                {
        //                    nResult = true;
        //                }
        //            }
        //            objCnx.CierraConsulta();

        //        }
        //        else
        //        {
        //            //sbProceso.Text = objCnx.MsgProceso;
        //        }
        //        objCnx.CierraConexionSinTMF();
        //    }

        //    return nResult;
        //}

        //private bool CuentaRegistro()
        //{
        //    bool nResult = false;
        //    if (objCnx.AbreConexionSinTMF())
        //    {
        //        if (objCnx.EjecutaConsultaSP("sp_ApliConteoCiclico"
        //            , new String[] { "@pOpcion", "@pConteoID", "@pUsuarioID"
        //                           , "@pProducto", "@pLote", "@pLote1", "@pUbicacion"
        //                           , "@pCantidad", "@pTipoId"
        //                           , "@pProductoBase", "@pLoteBase", "@pUbicacionBase", "@pIdCliente"  }
        //            , new object[] { 5, glIdConteo, objInicio.Usuario
        //                           , Prod, LoteND, "", Ubic
        //                           , int.Parse(Cantidad.ToString()) , glIdTipo
        //                           , glProductoBase, glLoteBase, glUbicacionBase, objInicio.IdCliente.Trim()}, ref gl_Desconexion))
        //        {
        //            while (objCnx.Rd.Read())
        //            {
        //                if (objCnx.getShort("ERROR_NUMBER") != 0)
        //                {
        //                    //sbProceso.Text = objCnx.getObject("ERROR_MESSAGE").ToString();
        //                    nResult = false;
        //                }
        //                else
        //                {
        //                    //sbProceso.Text = "";
        //                    nResult = true;
        //                }
        //            }
        //            objCnx.CierraConsulta();
        //        }
        //        else
        //        {
        //            //sbProceso.Text = objCnx.MsgProceso;
        //        }
        //        objCnx.CierraConexionSinTMF();
        //    }
        //    return nResult;
        //}

        //private bool ActualizaPaquete()
        //{
        //    bool nResult = false;
        //    if (objCnx.AbreConexionSinTMF())
        //    {
        //        if (objCnx.EjecutaConsultaSP("sp_ApliConteoCiclico"
        //            , new String[] { "@pOpcion", "@pConteoID", "@pUsuarioID", "@pProducto", "@pLote", "@pLote1", "@pUbicacion"
        //                           , "@pCantidad", "@pTipoId", "@pProductoBase", "@pLoteBase", "@pUbicacionBase" , "@pIdCliente" }
        //            , new object[] { 14, glPaqueteID, objInicio.Usuario
        //                           , "", "", "", ""
        //                           , Cantidad, 0
        //                           , "", "", "", objInicio.IdCliente.Trim()}, ref gl_Desconexion))
        //        {
        //            while (objCnx.Rd.Read())
        //            {
        //                if (objCnx.getShort("ERROR_NUMBER") != 0)
        //                {
        //                    //sbProceso.Text = objCnx.getObject("ERROR_MESSAGE").ToString();
        //                    nResult = false;
        //                }
        //                else
        //                {
        //                    //sbProceso.Text = "";
        //                    nResult = true;
        //                }
        //            }
        //            objCnx.CierraConsulta();
        //        }
        //        else
        //        {
        //            //sbProceso.Text = objCnx.MsgProceso;
        //        }
        //        objCnx.CierraConexionSinTMF();
        //    }
        //    return nResult;
        //}

        //public void ObtieneCantidadPaquete()
        //{
        //    if (objCnx.AbreConexionSinTMF())
        //    {
        //        if (objCnx.EjecutaConsultaSP("sp_ApliConteoCiclico"
        //            , new String[] { "@pOpcion", "@pConteoID", "@pUsuarioID", "@pProducto", "@pLote", "@pLote1", "@pUbicacion"
        //                           , "@pCantidad", "@pTipoId", "@pProductoBase", "@pLoteBase", "@pUbicacionBase", "@pIdCliente"  }
        //            , new object[] { 13, glIdConteo, objInicio.Usuario
        //                           , "", "", "", ""
        //                           , 0, glIdTipo
        //                           , glProductoBase, glLoteBase, glUbicacionBase, objInicio.IdCliente.Trim()}, ref gl_Desconexion))
        //        {
        //            while (objCnx.Rd.Read())
        //            {
        //                glPaqueteID = objCnx.getInt("PaqueteID");
        //                glCantidadPaquete = objCnx.getInt("CantidadFisica");
        //                //sbProceso.Text = "";
        //            }
        //        }
        //        //sbProceso.Text = objCnx.MsgProceso;
        //        objCnx.CierraConexionSinTMF();
        //    }

        //}

        //private void FrmEjecutaCC_Load(object sender, EventArgs e)
        //{
        //    ReCargaSecion();
        //}

        //public override void CargaValoresIniciales()
        //{
        //    ObtieneCantidadPaquete();
        //    CargaListas();
        //}



        //public bool ObtenDatosUPL(ref string strProducto, ref string strLote, ref string strUbicacion)
        //{
        //    strProducto = "";
        //    strLote = "";
        //    strUbicacion = "";

        //    bool ExisteRegistro = false;

        //    if (objCnx.AbreConexionSinTMF())
        //    {
        //        if (objCnx.EjecutaConsultaSP("sp_ApliConteoCiclico"
        //            , new String[] { "@pOpcion", "@pConteoID", "@pUsuarioID"
        //                           , "@pProducto", "@pLote", "@pLote1", "@pUbicacion"
        //                           , "@pCantidad", "@pTipoId"
        //                           , "@pProductoBase", "@pLoteBase", "@pUbicacionBase" }
        //            , new object[] { 11, glIdConteo, objInicio.Usuario
        //                           , "", "", "", ""
        //                           , 0, glIdTipo
        //                           , "", "", ""}))
        //        {
        //            while (objCnx.Rd.Read())
        //            {
        //                switch (glIdTipo)
        //                {
        //                    case 1:
        //                        strUbicacion = objCnx.getString("Ubicacion");
        //                        strProducto = objCnx.getString("Producto");
        //                        ExisteRegistro = true;
        //                        break;
        //                    case 2:
        //                        strUbicacion = objCnx.getString("Ubicacion");
        //                        strLote = objCnx.getString("Lote");
        //                        ExisteRegistro = true;
        //                        break;
        //                    case 3:
        //                        strUbicacion = objCnx.getString("Ubicacion");
        //                        strProducto = objCnx.getString("Producto");
        //                        strLote = objCnx.getString("Lote");
        //                        ExisteRegistro = true;
        //                        break;
        //                    case 4:
        //                        strUbicacion = objCnx.getString("Ubicacion");
        //                        ExisteRegistro = true;
        //                        break;
        //                    case 5:
        //                        strUbicacion = objCnx.getString("Ubicacion");
        //                        strProducto = objCnx.getString("Producto");
        //                        ExisteRegistro = true;
        //                        break;
        //                }


        //            }
        //        }
        //        sbProceso.Text = objCnx.MsgProceso;
        //        objCnx.CierraConexionSinTMF();

        //    }
        //    return ExisteRegistro;
        //}


        //public void ObtenDatosCantidad(ref int inCantidad, string strProducto, string strLote, string strUbicacion)
        //{
        //    if (objCnx.AbreConexionSinTMF())
        //    {
        //        if (objCnx.EjecutaConsultaSP("sp_ApliConteoCiclico"
        //            , new String[] { "@pOpcion", "@pConteoID", "@pUsuarioID"
        //                           , "@pProducto", "@pLote", "@pLote1", "@pUbicacion"
        //                           , "@pCantidad", "@pTipoId"
        //                           , "@pProductoBase", "@pLoteBase", "@pUbicacionBase" , "@pIdCliente" }
        //            , new object[] { 12, glIdConteo, objInicio.Usuario
        //                           , "", "", "", ""
        //                           , 0, glIdTipo
        //                           , strProducto, strLote, strUbicacion, objInicio.IdCliente.Trim()}, ref gl_Desconexion))
        //        {
        //            while (objCnx.Rd.Read())
        //            {   //Cantidad del Registro del Detalle del Conteo
        //                inCantidad = objCnx.getInt("Cantidad");
        //            }
        //        }
        //        //sbProceso.Text = objCnx.MsgProceso;
        //        objCnx.CierraConexionSinTMF();
        //    }
        //}


        //public override void PreparaPantalla(String Accion)
        //{
        //    switch (Accion)
        //    {
        //        case "Load":

        //            //Limpia Controles.

        //            //lvListAtt.Items.Clear();
        //            Prod = "";
        //            LoteND = "";
        //            Ubic = "";
        //            Cantidad = 0;

        //            break;
        //        case "Contado":

        //            //Limpia Controles

        //            Prod = "";
        //            LoteND = "";
        //            Ubic = "";
        //            Cantidad = 0;

        //            //btnGuardar.Focus();
        //            break;
        //    }
        //}


        private void CargaListas()
        {
            //lvListAtt.Items.Clear();

            Agrega_Atributos("NOMBRE", glNombreConteo);
            Agrega_Atributos("TIPO CONTEO", glIdTipoDesc);

            Agrega_Atributos("UBICACION", glUbicacionBase);
            Agrega_Atributos("PRODUCTO", glProductoBase);
            Agrega_Atributos("LOTE", glLoteBase);

            Ubic = glUbicacionBase;
            Prod = glProductoBase;
            LoteND = glLoteBase;

            if (!glCantidadPaquete.Equals(0)) Cantidad = glCantidadPaquete;
            else Cantidad = 0;
        }

        private void Agrega_Atributos(String strAtt, String strValor)
        {
            //ListViewItem oItem;
            //oItem = null;
            //oItem = new ListViewItem();
            //oItem.Text = strAtt;
            //oItem.ImageIndex = 0;
            //oItem = lvListAtt.Items.Add(oItem);
            //oItem.SubItems.Add(strValor);

        }

        //private void Guardar()
        //{
        //    if (ValidacionExternaCierraCC())
        //    {
        //        if (CierraCC())
        //        {
        //            //                sbProceso.Text = "Cierre de Línea de Conteo Exitoso...";
        //        }
        //    }
        //}

        //private bool ValidacionExternaCierraCC()
        //{
        //    bool nResult = false;
        //    if (objCnx.AbreConexionSinTMF())
        //    {
        //        if (objCnx.EjecutaConsultaSP("sp_ApliConteoCiclico"
        //            , new String[] { "@pOpcion", "@pConteoID", "@pUsuarioID"
        //                           , "@pProducto", "@pLote", "@pLote1", "@pUbicacion"
        //                           , "@pCantidad", "@pTipoId"
        //                           , "@pProductoBase", "@pLoteBase", "@pUbicacionBase", "@pIdCliente"  }
        //            , new object[] { 6, glIdConteo, objInicio.Usuario
        //                           , "", "", "", ""
        //                           , 0 , glIdTipo
        //                           , glProductoBase, glLoteBase, glUbicacionBase,objInicio.IdCliente.Trim()}, ref gl_Desconexion))
        //        {
        //            while (objCnx.Rd.Read())
        //            {
        //                short nError_Inv = objCnx.getShort("ERROR_NUMBER");
        //                if (nError_Inv < 0)
        //                {
        //                    String strMsg = objCnx.getString("ERROR_MESSAGE");
        //                    //nResult = (DialogResult.Yes == MessageBox.Show(strMsg.Trim(), "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2));

        //                }
        //                else if (nError_Inv > 0)
        //                {
        //                    //sbProceso.Text = objCnx.getObject("ERROR_MESSAGE").ToString();
        //                    nResult = false;
        //                }
        //                else
        //                {
        //                    nResult = true;
        //                }
        //            }
        //            objCnx.CierraConsulta();

        //        }
        //        else
        //        {
        //            //sbProceso.Text = objCnx.MsgProceso;
        //        }
        //        objCnx.CierraConexionSinTMF();
        //    }

        //    return nResult;
        //}

        //private bool CierraCC()
        //{
        //    bool nResult = false;
        //    if (objCnx.AbreConexionSinTMF())
        //    {
        //        if (objCnx.EjecutaConsultaSP("sp_ApliConteoCiclico"
        //            , new String[] { "@pOpcion", "@pConteoID", "@pUsuarioID"
        //                           , "@pProducto", "@pLote", "@pLote1", "@pUbicacion"
        //                           , "@pCantidad", "@pTipoId"
        //                           , "@pProductoBase", "@pLoteBase", "@pUbicacionBase", "@pIdCliente"  }
        //            , new object[] { 7, glIdConteo, objInicio.Usuario
        //                           , "", "", "", ""
        //                           , 0 , glIdTipo
        //                           , glProductoBase, glLoteBase, glUbicacionBase, objInicio.IdCliente.Trim()}, ref gl_Desconexion))
        //        {
        //            while (objCnx.Rd.Read())
        //            {
        //                if (objCnx.getShort("ERROR_NUMBER") != 0)
        //                {
        //                    //sbProceso.Text = objCnx.getObject("ERROR_MESSAGE").ToString();
        //                    nResult = false;
        //                }
        //                else
        //                {
        //                    nResult = true;
        //                    //sbProceso.Text = "";
        //                }
        //            }
        //            objCnx.CierraConsulta();
        //        }
        //        else
        //        {
        //            //sbProceso.Text = objCnx.MsgProceso;
        //        }
        //        objCnx.CierraConexionSinTMF();
        //    }
        //    return nResult;
        //}

        //private void pbInventario_Click(object sender, EventArgs e)
        //{
        //    sbProceso.Text = "";
        //    FrmDetalleConteo FDC = new FrmDetalleConteo();
        //    AbreForm(FDC, glIdConteo.ToString(), glIdTipo.ToString(), glLoteBase, glProductoBase, glUbicacionBase, "", "", "", "", "");
        //}


        public void CargaPaquete(string valuePaquete)
        {
            String[] arrStr = valuePaquete.ToString().Split('@');

            glPaqueteID = int.Parse(arrStr[0]);
            Prod = arrStr[1];
            LoteND = arrStr[2];
            Ubic = arrStr[3];
            Cantidad = int.Parse(arrStr[4]);
            glCantidadPaquete = int.Parse(arrStr[4]);
        }

        //private void FrmEjecutaCC_Closing(object sender, CancelEventArgs e)
        //{
        //    CierraForm(false);
        //}
    }
}
