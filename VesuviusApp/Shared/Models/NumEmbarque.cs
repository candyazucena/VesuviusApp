using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record NumEmbarque
    {        
        public string NUM_EMBARQUE { get; set; }
    }
}