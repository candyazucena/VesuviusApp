using System;

namespace VesuviusApp.Client.Clases
{
    public class clsFormat
    {
        public string FormatFecha(DateTime dt)
        {
            string _nResult = "";
            _nResult = ((Convert.ToString(dt.Month).Length == 1) ? "0" + Convert.ToString(dt.Month) : Convert.ToString(dt.Month)) + "/";
            _nResult += ((Convert.ToString(dt.Day).Length == 1) ? "0" + Convert.ToString(dt.Day) : Convert.ToString(dt.Day)) + "/";
            _nResult += Convert.ToString(dt.Year);

            return _nResult;
        }

        public string FormatFecha8Digitos(DateTime dt)
        {
            string _nResult = "";
            _nResult = ((Convert.ToString(dt.Day).Length == 1) ? "0" + Convert.ToString(dt.Day) : Convert.ToString(dt.Day));
            _nResult += ((Convert.ToString(dt.Month).Length == 1) ? "0" + Convert.ToString(dt.Month) : Convert.ToString(dt.Month));
            _nResult += Convert.ToString(dt.Year);

            return _nResult;
        }
        public bool EsNumerico(string val)
        {

            bool nResult = true;
            try
            {
                val = val.Trim();

                if (val.Length == 0) return false;

                double db = Convert.ToDouble(val);
            }
            catch (Exception e)
            {
                System.Console.Out.WriteLine(e.Message);
                nResult = false;
            }

            return nResult;
            //Regex _isNumber = new Regex(@"^d+$");
            //Match m = _isNumber.Match(val);
            //return m.Success;

        }

        //public bool ValidaFecha(string strFecha, ref StatusBar vrSbMsg)
        public bool ValidaFecha(string strFecha)
        {
            bool nResult = true;

            if (strFecha.Length != 6)
            {
                nResult = false;
                //vrSbMsg.Text = "El formato de Fecha requiere 6 digitos";
            }
            else
            {
                if (!EsNumerico(strFecha))
                {
                    nResult = false;
                    //vrSbMsg.Text = "El valor no es numerico";
                }
                else
                {
                    try
                    {
                        Int32 IAno = Convert.ToInt32("20" + strFecha.Substring(0, 2));
                        Int32 IMes = Convert.ToInt32(strFecha.Substring(2, 2));
                        Int32 IDia = Convert.ToInt32(strFecha.Substring(4, 2));

                        DateTime Fecha = new DateTime(IAno, IMes, IDia);

                        if (Fecha.Year != IAno || Fecha.Month != IMes || Fecha.Day != IDia)
                        {
                            nResult = false;
                        }

                    }
                    catch (Exception e)
                    {
                        System.Console.Out.WriteLine(e.Message);
                        nResult = false;

                    }

                    //if (nResult) vrSbMsg.Text = "";
                    //else vrSbMsg.Text = "Fecha Invalida";
                }

            }


            return nResult;
        }
    }
}
