using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExamenPractico.Models
{
    public class Cancion
    {
        public string title { get; set; }
        public List<string> artists { get; set; }
        public string album { get; set; }
        public List<string> genres { get; set; }
        public string release_date { get; set; }
        public int duration_ms { get; set; }

        public int code { get; set; }
        public string msg { get; set; }


    }
}