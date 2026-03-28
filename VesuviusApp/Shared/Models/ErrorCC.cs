using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VesuviusApp.Shared.Models
{
    public partial class ErrorCC
    {
        public short ERROR_NUMBER { get; set; }
        public string ERROR_MESSAGE { get; set; }
    }
}