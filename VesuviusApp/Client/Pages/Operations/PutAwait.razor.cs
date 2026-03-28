using ClosedXML.Excel;
using LanguageExt;
using MatBlazor;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using VesuviusApp.Client.Services;
using VesuviusApp.Shared.Models;

namespace VesuviusApp.Client.Pages.Operations
{
    public partial class PutAwait
    {
        [Inject] HttpClient HttpClient { get; set; }
        [Inject] ApiSession ApiSession { get; set; }
        [Inject] IJSRuntime JSRuntime { get; set; }

        public List<PutAwaitList> PutAwaitListList = new List<PutAwaitList>();
        public List<OC_Cab> DetOC_CabList = new List<OC_Cab>();
        public List<Error> ErrorList = new List<Error>();
        public List<ErrorCC> ErrorCCList = new List<ErrorCC>();
        public List<ErrorPL> ErrorPLList = new List<ErrorPL>();

        PutAwaitList PutAwaitList = new PutAwaitList();
        CreaPutAwait creaPutAwait = new CreaPutAwait(); 

        public string producto = "", Ubi_Actual = "", Ubi_Sugerida= "", Ubi_Destino= "", orden = "", Cantidad ="";
        public string Linea_Num = "", Lote_ND = "", Lote_Prov = "", Estado = "", FechaCreacion = "";
        
        string usuario = "", nErrorMsg = "", strMsg ="", strRowID = "";
        short nErrorNum = 0;
        Guid usuarioRowID = Guid.Empty;
        bool Errores = false;
        private string _currentSelectedTask;


        bool dialogIsOpen = false; //Dialogo de Detalle de PutAwait
        bool dialogIsOpenGenerico = false; //Dialogo generico de PutAwait
        public bool IsLoading { get; set; }
        public async Task ConsultaDetallePAOnClick(string ord)
        {
            orden = ord;
            if (!orden.Trim().Equals(""))
            {
                await BuscarListaPutAwait(orden);
                if (PutAwaitListList.Count() <= 0)
                {
                    OpenDialog();
                }
                StateHasChanged();               
            }
        }
        public async Task<List<PutAwaitList>> BuscarListaPutAwait(string orden)
        {
            if (orden == "")
            {
                return null;
            }
            //StoreProcedure sp_Consultas, parametros: 
            var response = await HttpClient.GetFromJsonAsync<List<PutAwaitList>>($"CargaDetOrdPutAwait/PutAwaitList/{orden.Trim()}");
            PutAwaitListList = response.ToList();
            Console.WriteLine("La lista tiene" + PutAwaitListList.Count());
            return PutAwaitListList;
        }

        public void SelectionChangedEvent(object row)
        {
            if (row == null)
            {
                _currentSelectedTask = "";
            }
            else
            {
                //Obtengo los datos de la linea de la Orden de PutAwait (PA) para el moovimiento de ubicacion del material.
                _currentSelectedTask = $"{((PutAwaitList)row).RowId}";
                Linea_Num = $"{((PutAwaitList)row).Linea_Num}";
                producto = $"{((PutAwaitList)row).Producto}";
                Ubi_Actual = $"{((PutAwaitList)row).Ubi_Actual}";
                Ubi_Sugerida = $"{((PutAwaitList)row).Ubi_Sugerida}";                

                Lote_ND = $"{((PutAwaitList)row).Lote_ND}";
                Lote_Prov = $"{((PutAwaitList)row).Lote_Prov}";
                Cantidad = $"{((PutAwaitList)row).Cantidad.ToString()}";
                Estado = $"{((PutAwaitList)row).Estado}";
                FechaCreacion = $"{((PutAwaitList)row).Fecha_Creacion}";
                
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

        public void OpenDialogGenerico()
        {
            dialogIsOpenGenerico = true;
        }
        public void CloseDialogGenerico()
        {
            dialogIsOpenGenerico = false;
        }
        void SortDataDetOrd(MatSortChangedEvent sort)
        {
            PutAwaitListList = PutAwaitListList.ToList();
            if (!(sort == null || sort.Direction == MatSortDirection.None || string.IsNullOrEmpty(sort.SortId)))
            {
                Comparison<VesuviusApp.Shared.Models.PutAwaitList>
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
                        PutAwaitListList.Sort((s1, s2) => -1 * comparison(s1, s2));
                    }
                    else
                    {
                        PutAwaitListList.Sort(comparison);
                    }
                }
            }
        }


        protected override async Task OnInitializedAsync()
        {
            orden = "";
            var result = await ApiSession.GetUser();
            usuario = result.Value.UserName;
            usuarioRowID = result.Value.Id;

            await BuscarOrdenDeEntrada();
        }

        public async Task BuscarOrdenDeEntrada()
        {
            await BuscarOrdenPutAwait();         
        }

        public async Task<List<OC_Cab>> BuscarOrdenPutAwait()
        {            
            //StoreProcedure sp_Consultas, parametros: opcion 113.
            var response = await HttpClient.GetFromJsonAsync<List<OC_Cab>>($"CargaOrdPutAwait/PutAwaitList");
            DetOC_CabList = response.ToList();
            Console.WriteLine("La lista tiene" + DetOC_CabList.Count());
            return DetOC_CabList;
        }

        public async Task GeneraPutAwaitOnClick()
        {
            if (!orden.Trim().Equals(""))
            {
                await GeneraPutAwait();
                if (nErrorNum == 0)
                {
                    await BuscarListaPutAwait(orden);
                    if (PutAwaitListList.Count() >= 1)
                    {
                        //OpenDialogGenerico();                        
                    }
                    else 
                    {
                        strMsg = "No se generó Lista de PutAwait.";
                        OpenDialogGenerico();
                    }
                    CloseDialog();
                    StateHasChanged();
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
        
        public async Task CambiaCajaXCaja()        
        {
            if (!(string.IsNullOrEmpty(Ubi_Destino)))
            {
                if (Ubi_Destino.Length.Equals(10))
                {
                    await ValidaEstadoTipoUbi_SP();
                    if (nErrorNum == 0)
                    {
                        await CambioUbi_SP();
                        if (nErrorNum == 0)
                        {
                            await CierrePutAwaitLine();
                            if (nErrorNum == 0)
                            {
                                nErrorMsg = "Cambio de Ubicacion de la Tarima exitoso...";
                                producto = "";
                                Ubi_Actual = "";
                                Ubi_Sugerida = "";
                                Ubi_Destino = "";
                                Cantidad = ""; 
                                Lote_ND = "";
                                Lote_Prov = "";
                                Estado = "";
                                FechaCreacion = "";
                            }
                        }
                    }
                }
            }
        }


        public async Task<List<ErrorPL>> ValidaEstadoTipoUbi_SP()
        {
            CambiaUbiXCaja CambiaUbiXCaja = new CambiaUbiXCaja();
            CambiaUbiXCaja.Opcion = 1;
            CambiaUbiXCaja.Producto = producto;
            CambiaUbiXCaja.LoteNitto = Lote_ND;
            CambiaUbiXCaja.LoteProv= Lote_Prov;
            CambiaUbiXCaja.Cantidad = Convert.ToInt32(Cantidad);
            CambiaUbiXCaja.UbiOrigen = Ubi_Actual;
            CambiaUbiXCaja.UbiDestino= Ubi_Destino;
            CambiaUbiXCaja.Razon= "";
            CambiaUbiXCaja.Ref = "";
            CambiaUbiXCaja.Usuario= usuario;
            CambiaUbiXCaja.IdKey = "";
            CambiaUbiXCaja.ArrayUbicacion = "";
            CambiaUbiXCaja.Cliente = "Vesu";

            var response = await HttpClient.PostAsJsonAsync<CambiaUbiXCaja>($"CambioUbiCajaxCajaOp1/Inv_Prod_Cajas", CambiaUbiXCaja);
            ErrorPLList = await response.Content.ReadFromJsonAsync<List<ErrorPL>>();
            Console.WriteLine("La lista tiene " + ErrorPLList.Count());
            foreach (var index in ErrorPLList)
            {
                nErrorNum = index.ERROR_INV;
                nErrorMsg = index.ERROR_MESSAGE;
                strRowID = index.ROW_ID;
            }

            if (nErrorNum < 0)
            {
                strMsg = nErrorMsg.ToString().Replace("@Brinco", "\r\n");
                OpenDialogGenerico();
                Errores= false;                
            }
            else if (nErrorNum > 0)
            {
                strMsg = nErrorMsg.ToString();
                OpenDialogGenerico();
                Errores = false;
            }            

            return ErrorPLList;
        }

        public async Task<List<Error>> CambioUbi_SP()
        {
            CambiaUbiXCaja CambiaUbiXCaja = new CambiaUbiXCaja();
            CambiaUbiXCaja.Opcion = 2;
            CambiaUbiXCaja.Producto = producto;
            CambiaUbiXCaja.LoteNitto = Lote_ND;
            CambiaUbiXCaja.LoteProv = Lote_Prov;
            CambiaUbiXCaja.Cantidad = Convert.ToInt32(Cantidad);
            CambiaUbiXCaja.UbiOrigen = Ubi_Actual;
            CambiaUbiXCaja.UbiDestino = Ubi_Destino;
            CambiaUbiXCaja.Razon = "";
            CambiaUbiXCaja.Ref = "";
            CambiaUbiXCaja.Usuario = usuario;
            CambiaUbiXCaja.IdKey = strRowID;
            CambiaUbiXCaja.ArrayUbicacion = "";
            CambiaUbiXCaja.Cliente = "Vesu";

            var response = await HttpClient.PostAsJsonAsync<CambiaUbiXCaja>($"CambioUbiCajaxCajaOp2/Inv_Prod_Cajas/", CambiaUbiXCaja);
            ErrorList = await response.Content.ReadFromJsonAsync<List<Error>>();
            Console.WriteLine("La lista tiene " + ErrorList.Count());

            foreach (var index in ErrorList)
            {
                nErrorNum = index.ERROR_NUMBER;
                nErrorMsg = index.ERROR_MESSAGE;
            }
            
            return ErrorList;
        }

        public async Task<List<Error>> CierrePutAwaitLine()
        {
            CierraPutAwait CierraPutAwait = new CierraPutAwait();
            CierraPutAwait.Opcion = 1;
            CierraPutAwait.Ola_Num = orden;
            CierraPutAwait.Producto = producto;
            CierraPutAwait.Lote_ND = Lote_ND;
            CierraPutAwait.Lote_Prov = Lote_Prov;
            CierraPutAwait.Ubi_Actual = Ubi_Actual;
            CierraPutAwait.Ubi_Sugerida = Ubi_Destino;            

            var response = await HttpClient.PostAsJsonAsync<CierraPutAwait>($"CierrePutAwaitLine/PutAwaitList/", CierraPutAwait);
            ErrorList = await response.Content.ReadFromJsonAsync<List<Error>>();
            Console.WriteLine("La lista tiene " + ErrorList.Count());

            foreach (var index in ErrorList)
            {
                nErrorNum = index.ERROR_NUMBER;
                nErrorMsg = index.ERROR_MESSAGE;
            }

            return ErrorList;
        }

        public async Task<List<PutAwaitList>> ConsultaUbiSugeridaOnClick()
        {
            if (!(string.IsNullOrEmpty(orden) || string.IsNullOrEmpty(Lote_Prov)))
            {
                var response = await HttpClient.GetFromJsonAsync<List<PutAwaitList>>($"ConsultaUbiSugeridaOnClick/PutAwaitList/{orden}/{Lote_Prov}");
                PutAwaitListList = response.ToList();
                Console.WriteLine("La lista tiene " + PutAwaitListList.Count());

                foreach (var index in PutAwaitListList)
                {
                    producto = index.Producto;
                    Ubi_Sugerida = index.Ubi_Sugerida;
                    Ubi_Actual = index.Ubi_Actual;
                    Lote_ND = index.Lote_ND;
                    Cantidad = index.Cantidad.ToString();
                }
            }
            return PutAwaitListList;
        }


        public async Task DownloadExcelDocument()
        {
            if (!orden.Trim().Equals(""))
            {
                await ConsultaDetallePAOnClick(orden);
                using (var book = new ClosedXML.Excel.XLWorkbook())
                {
                    ClosedXML.Excel.IXLWorksheet worksheet = book.AddWorksheet("Put Await");

                    worksheet.Cell(1, 1).Value = "Numero de Ola";
                    worksheet.Cell(1, 2).Value = "Numero de Línea";
                    worksheet.Cell(1, 3).Value = "Ubicacion Actual";
                    worksheet.Cell(1, 4).Value = "Ubicacion Sugerida";
                    worksheet.Cell(1, 5).Value = "Producto";
                    worksheet.Cell(1, 6).Value = "Lot Sup";
                    worksheet.Cell(1, 7).Value = "Serial Lot";
                    worksheet.Cell(1, 8).Value = "Cantidad";
                    worksheet.Cell(1, 9).Value = "Usuario";
                    worksheet.Cell(1, 10).Value = "Fecha Creacion";
                    worksheet.Cell(1, 11).Value = "Estado";

                    var cabecera = worksheet.Range("A1:K1");
                    cabecera.Style.Font.SetFontSize(12).Font.SetFontColor(XLColor.Blue).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    var RangeColumn = worksheet.Columns("A:K");
                    RangeColumn.Width = 25;
                    RangeColumn.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    var RangeUrl = worksheet.Column("L");
                    RangeUrl.Width = 70;
                    RangeUrl.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    worksheet.RangeUsed().SetAutoFilter();

                    ushort index = 1;

                    foreach (var u in PutAwaitListList)
                    {
                        worksheet.Cell(index + 1, 1).Value = u.Ola_Num;
                        worksheet.Cell(index + 1, 2).Value = u.Linea_Num;
                        worksheet.Cell(index + 1, 3).Value = u.Ubi_Actual;
                        worksheet.Cell(index + 1, 4).Value = u.Ubi_Sugerida;
                        worksheet.Cell(index + 1, 5).Value = u.Producto;
                        worksheet.Cell(index + 1, 6).Value = u.Lote_ND;
                        worksheet.Cell(index + 1, 7).Value = u.Lote_Prov;
                        worksheet.Cell(index + 1, 8).Value = u.Cantidad;
                        worksheet.Cell(index + 1, 9).Value = u.Usuario_ID;
                        worksheet.Cell(index + 1, 10).Style.NumberFormat.Format = "dd/MMMM/yyyy HH:mm:ss";
                        worksheet.Cell(index + 1, 10).Value = u.Fecha_Creacion.ToString("dd/MMMM/yyyy HH:mm:ss");
                        worksheet.Cell(index + 1, 11).Value = u.Estado;


                        index++;
                    }
                    var range = worksheet.Range($"A1:K{index}");

                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                    worksheet.PageSetup.AdjustTo(100);
                    worksheet.PageSetup.PrintAreas.Add($"A1:K{index}");

                    worksheet.PageSetup.AddHorizontalPageBreak(35);
                    worksheet.PageSetup.SetRowsToRepeatAtTop(1, 1);
                    worksheet.PageSetup.PageOrder = XLPageOrderValues.OverThenDown;
                    worksheet.PageSetup.PagesWide = 1; //Ajustar el ancho de impresión a 1 página

                    using (var stream = new System.IO.MemoryStream())
                    {
                        book.SaveAs(stream);
                        book.Dispose();
                        var content = stream.ToArray();
                        stream.Dispose();
                        var fileName = $"PutAwait_{DateTime.Now}.xlsx";
                        await JSRuntime.InvokeAsync<object>("saveFile", fileName, Convert.ToBase64String(content));
                    }
                }
            }
        }


    }
}
