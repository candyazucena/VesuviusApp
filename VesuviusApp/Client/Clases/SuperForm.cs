namespace Vesuvius.Client.Clases
{

    //public class SuperForm : System.Windows.Forms.Form
    //{
    //    public System.Windows.Forms.Form FormularioPrevio = null;

    //    protected int gl_Desconexion;
    //    protected bool gl_EjecutaProducto;

    //    protected clsInicio objInicio;
    //    protected clsConexion objCnx = new clsConexion();
    //    protected clsFormat objFormat = new clsFormat();

    //    protected void ReCargaSecion()
    //    {
    //        gl_EjecutaProducto = true;
    //        if (FormularioPrevio is SuperForm)
    //        {
    //            objInicio = ((SuperForm)FormularioPrevio).objInicio;
    //            BuscaInfoSesion();
    //        }
    //        else
    //        {
    //            objInicio = (clsInicio)this.Tag;
    //        }

    //        PreparaPantalla("Load");
    //        CargaValoresIniciales();
    //    }

    //    private void BuscaInfoSesion()
    //    {

    //    }

    //    public virtual void PreparaPantalla(String Accion)
    //    {
    //    }

    //    public virtual void CargaValoresIniciales()
    //    {
    //    }

    //    private void InitializeComponent()
    //    {
    //        this.SuspendLayout();
    //        // 
    //        // SuperForm
    //        // 
    //        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
    //        this.ClientSize = new System.Drawing.Size(240, 294);
    //        this.Name = "SuperForm";

    //        this.ResumeLayout(false);

    //    }

    //    private void SuperForm_Load(object sender, EventArgs e)
    //    {

    //    }

    //    protected void CierraForm(bool flagRecarga)
    //    {
    //        if (FormularioPrevio != null)
    //        {
    //            if (FormularioPrevio is SuperForm)
    //            {
    //                if (flagRecarga) ((SuperForm)FormularioPrevio).ReCargaSecion();
    //                this.FormularioPrevio.Show();
    //            }
    //        }
    //    }

    //    protected void AbreForm(SuperForm newForm, String strVar1, String strVar2, String strVar3, String strVar4, String strVar5
    //        , String strVar6, String strVar7, String strVar8, String strVar9, String strVar10)
    //    {
    //        newForm.FormularioPrevio = this;
    //        PreparaPantalla("Cierre");
    //        if (newForm is frmSelectOrden_PickList)
    //        {
    //            ((frmSelectOrden_PickList)newForm).gl_TipoPantalla = strVar1;
    //            ((frmSelectOrden_PickList)newForm).gl_TipoOrden = strVar2;
    //        }
    //        else if (newForm is FrmEntradaMaterialesPT)
    //        {
    //            ((FrmEntradaMaterialesPT)newForm).gl_Orden = strVar1;
    //        }
    //        else if (newForm is FrmEntradaMaterialMP)
    //        {
    //            ((FrmEntradaMaterialMP)newForm).gl_Orden = strVar1;
    //        }
    //        else if (newForm is FrmPickeo)
    //        {
    //            ((FrmPickeo)newForm).gl_PickList = strVar1;
    //        }
    //        else if (newForm is FrmDetalleOrdenPT)
    //        {
    //            ((FrmDetalleOrdenPT)newForm).NumOrden = strVar1;
    //        }
    //        else if (newForm is FrmDetalleFacturaMP)
    //        {
    //            ((FrmDetalleFacturaMP)newForm).NumFac = strVar1;
    //        }
    //        else if (newForm is FrmInvxUbi)
    //        {
    //            ((FrmInvxUbi)newForm).Orden = strVar1;
    //            ((FrmInvxUbi)newForm).Ubicacion = strVar2;
    //            ((FrmInvxUbi)newForm).glTipoOrden = strVar3;
    //        }
    //        else if (newForm is FrmConsultaPickList)
    //        {
    //            ((FrmConsultaPickList)newForm).NumPL = strVar1;
    //        }
    //        else if (newForm is FrmDetalleUbi)
    //        {
    //            ((FrmDetalleUbi)newForm).strProducto = strVar1;
    //            ((FrmDetalleUbi)newForm).strUbicacionDest = strVar2;
    //            ((FrmDetalleUbi)newForm).strUbicacionOrig = strVar3;
    //        }
    //        else if (newForm is FrmAddUbicacion)
    //        {
    //            ((FrmAddUbicacion)newForm).strArrayUbic = strVar1;
    //            ((FrmAddUbicacion)newForm).strUbicacionDest = strVar2;
    //            ((FrmAddUbicacion)newForm).strProducto = strVar3;
    //            ((FrmAddUbicacion)newForm).strUbicacionOrig = strVar4;
    //        }
    //        else if (newForm is FrmConteos)
    //        {
    //            ((FrmConteos)newForm).glIdConteo = int.Parse(strVar1);
    //            ((FrmConteos)newForm).glIdTipo = int.Parse(strVar2);
    //            ((FrmConteos)newForm).glIdTipoDesc = strVar3;
    //            ((FrmConteos)newForm).glNombreConteo = strVar4;

    //        }
    //        else if (newForm is FrmEjecutaCC)
    //        {
    //            ((FrmEjecutaCC)newForm).glIdConteo = int.Parse(strVar1);
    //            ((FrmEjecutaCC)newForm).glIdTipo = int.Parse(strVar2);
    //            ((FrmEjecutaCC)newForm).glIdTipoDesc = strVar3;
    //            ((FrmEjecutaCC)newForm).glNombreConteo = strVar4;
    //            ((FrmEjecutaCC)newForm).glProductoBase = strVar5;
    //            ((FrmEjecutaCC)newForm).glUbicacionBase = strVar6;
    //            ((FrmEjecutaCC)newForm).glLoteBase = strVar7;
    //            ((FrmEjecutaCC)newForm).glCantidad = int.Parse(strVar8);
    //        }
    //        else if (newForm is frmConsultaCajaEspecifica)
    //        {
    //            ((frmConsultaCajaEspecifica)newForm).glUbic = strVar1;
    //            ((frmConsultaCajaEspecifica)newForm).glProducto = strVar2;
    //            ((frmConsultaCajaEspecifica)newForm).glLote1 = strVar3;
    //        }
    //        else if (newForm is FrmConsDetPallet)
    //        {
    //            ((FrmConsDetPallet)newForm).NumOrdPL = strVar1;
    //            ((FrmConsDetPallet)newForm).NumPallet = int.Parse(strVar2);
    //            ((FrmConsDetPallet)newForm).pTipoOrden = strVar3;
    //            ((FrmConsDetPallet)newForm).pUbi = strVar4;
    //        }
    //        else if (newForm is FrmDetalleConteo)
    //        {
    //            ((FrmDetalleConteo)newForm).glIdConteo = int.Parse(strVar1);
    //            ((FrmDetalleConteo)newForm).glIdTipo = int.Parse(strVar2);
    //            ((FrmDetalleConteo)newForm).glLoteBase = strVar3;
    //            ((FrmDetalleConteo)newForm).glProductoBase = strVar4;
    //            ((FrmDetalleConteo)newForm).glUbicacionBase = strVar5;
    //        }



    //        newForm.ShowDialog();
    //        newForm.Dispose();
    //        newForm = null;
    //    }

    //    public bool fnGlValidaProducto(String strlcProducto, ref StatusBar vrSbMsg)
    //    {
    //        bool nResult = false;
    //        vrSbMsg.Text = "";

    //        if (objCnx.AbreConexionSinTMF())
    //        {   //Valida que el Producto este ligado al Cliente
    //            if (objCnx.EjecutaConsultaSP("sp_Consultas"
    //                , new String[] { "@pOpcion", "@pProd", "@OC_NUM", "@pUsuario", "@pCantidad", "@pLinea", "@pUbicacion", "@pLote1", "@pLote2", "@pROW_ID", "@pTipoOrden", "@pIdCliente" }
    //                , new object[] { 101, strlcProducto, "", objInicio.Usuario, 0, "", "", "", "", "", "", objInicio.IdCliente }, ref gl_Desconexion))
    //            {
    //                while (objCnx.Rd.Read())
    //                {
    //                    nResult = true;
    //                }
    //            }
    //            vrSbMsg.Text = objCnx.MsgProceso;
    //            objCnx.CierraConexionSinTMF();
    //        }

    //        return nResult;
    //    }


    //public bool fnGlValidaUbicacion(String strlcUbicacion, ref StatusBar vrSbMsg)
    //{
    //    bool nResult = false;
    //    vrSbMsg.Text = "";

    //    if (objCnx.AbreConexionSinTMF())
    //    {
    //        if (objCnx.EjecutaConsultaSP("sp_Consultas"
    //            , new String[] { "@pOpcion", "@pProd", "@OC_NUM", "@pUsuario", "@pCantidad", "@pLinea", "@pUbicacion", "@pLote1", "@pLote2", "@pROW_ID", "@pTipoOrden", "@pIdCliente" }
    //            , new object[] { 102, "", "", objInicio.Usuario, 0, "", strlcUbicacion, "", "", "", "", objInicio.IdCliente }, ref gl_Desconexion))
    //        {
    //            while (objCnx.Rd.Read())
    //            {
    //                nResult = true;
    //            }
    //        }
    //        vrSbMsg.Text = objCnx.MsgProceso;
    //        objCnx.CierraConexionSinTMF();
    //    }

    //    return nResult;
    //}

    //    public string fnGlObtenProductoXUbicacion(String strlcUbicacion, ref StatusBar vrSbMsg)
    //    {
    //        string nResult = "";
    //        vrSbMsg.Text = "";

    //        if (objCnx.AbreConexionSinTMF())
    //        {
    //            if (objCnx.EjecutaConsultaSP("sp_Consultas"
    //                , new String[] { "@pOpcion", "@pProd", "@OC_NUM", "@pUsuario", "@pCantidad", "@pLinea", "@pUbicacion", "@pLote1", "@pLote2", "@pROW_ID", "@pTipoOrden", "@pIdCliente" }
    //                , new object[] { 103, "", "", objInicio.Usuario, 0, "", strlcUbicacion, "", "", "", "", objInicio.IdCliente }, ref gl_Desconexion))
    //            {
    //                while (objCnx.Rd.Read())
    //                {

    //                    nResult = objCnx.getString("PRODUCTO").Trim();
    //                    if (nResult.Equals("*")) nResult = "";
    //                }
    //            }
    //            vrSbMsg.Text = objCnx.MsgProceso;
    //            objCnx.CierraConexionSinTMF();
    //        }

    //        return nResult;
    //    }

    //    public bool fnGlParseaYValidaProducto(ref TextBox vrTxtProducto, ref TextBox vrTxtLote, ref TextBox vrTxtCantidad, ref TextBox vrTxtLoteProv, ref StatusBar vrSbMsg)
    //    {
    //        string strTxtProducto = "";
    //        String strTxtLote = "";

    //        bool nResult = false;
    //        if (gl_EjecutaProducto)
    //        {
    //            // Inicializa Mensaje Error;
    //            vrSbMsg.Text = "";

    //            // Bloquea Parseos
    //            gl_EjecutaProducto = false;



    //            if (!vrTxtProducto.Text.Trim().Equals(""))
    //            {
    //                //Parsea Registro
    //                ParseaValores(ref vrTxtProducto, ref strTxtProducto, ref vrTxtLote, ref strTxtLote, ref vrTxtCantidad, ref vrTxtLoteProv, ref vrSbMsg);

    //                if (fnGlValidaProducto(vrTxtProducto.Text.Trim(), ref vrSbMsg))
    //                {
    //                    nResult = true;
    //                }

    //            }

    //            // Reactiva Parseos
    //            gl_EjecutaProducto = true;
    //        }
    //        return nResult;
    //    }

    //    private void ParseaValores(ref TextBox vrTxtProducto1, ref String strTxtProducto2, ref TextBox vrTxtLote1, ref String strTxtLote2, ref TextBox vrTxtCantidad, ref TextBox vrTxtCartonID, ref StatusBar vrSbMsg)
    //    {
    //        if (vrTxtProducto1.Text.Trim().Length > 20)
    //        {
    //            string strProducto = vrTxtProducto1.Text.Trim();
    //            if (objCnx.AbreConexionSinTMF())
    //            {
    //                if (objCnx.EjecutaConsultaSP("sp_Consultas"
    //                    , new String[] { "@pOpcion", "@pProd", "@OC_NUM", "@pUsuario", "@pCantidad", "@pLinea", "@pUbicacion", "@pLote1", "@pLote2", "@pROW_ID", "@pTipoOrden", "@pIdCliente" }
    //                    , new object[] { 104, "", "", objInicio.Usuario, 10, "", "", "", "", "", "", objInicio.IdCliente }, ref gl_Desconexion))
    //                {
    //                    while (objCnx.Rd.Read())
    //                    {
    //                        string strBuffer = "";
    //                        int intTotal = objCnx.getShort("INI_DAY") + objCnx.getShort("END_DAY") - 1;

    //                        if (strProducto.Length >= intTotal) strBuffer = strProducto.Substring(objCnx.getShort("INI_DAY"), objCnx.getShort("END_DAY"));

    //                        switch (objCnx.getString("TIPO_REG").Trim().ToUpper())
    //                        {
    //                            case "PRODUCTO1":
    //                                vrTxtProducto1.Text = strBuffer.Trim();
    //                                break;

    //                            case "PRODUCTO2":
    //                                strTxtProducto2 = strBuffer.Trim();
    //                                break;

    //                            case "LOTE1":
    //                                vrTxtLote1.Text = strBuffer.Trim();
    //                                break;

    //                            case "LOTE2":
    //                                strTxtLote2 = strBuffer.Trim();
    //                                break;

    //                            case "CANTIDAD":
    //                                vrTxtCantidad.Text = strBuffer.Trim();
    //                                break;

    //                            case "CARTONID":
    //                                vrTxtCartonID.Text = strBuffer.Trim();
    //                                break;
    //                        }
    //                    }

    //                    //Concatenamos el numero de Producto
    //                    vrTxtProducto1.Text = vrTxtProducto1.Text + strTxtProducto2;

    //                    //Concatenamos el Lote
    //                    vrTxtLote1.Text = vrTxtLote1.Text + strTxtLote2;

    //                }
    //                vrSbMsg.Text = objCnx.MsgProceso;
    //                objCnx.CierraConexionSinTMF();
    //            }
    //        }
    //    }



    //}
}
