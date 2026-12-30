using System;
using System.Collections.Generic;
using System.Text;

namespace HighwaytoDone_projektgrupp1.Models
{
    internal class Concert
    {
        public int Id { get; set; }
        public DateTime Datum { get; set; }
        public TimeSpan Tid { get; set; }
        public string Band { get; set; }
        public string Spelstalle { get; set; }
        public string Stad { get; set; }
        public decimal Pris { get; set; }
    }
}
