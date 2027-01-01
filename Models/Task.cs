using System;
using System.Collections.Generic;
using System.Text;

namespace HighwaytoDone_projektgrupp1.Models
{
    public class Task
    {
        public int Id{ get;set; }
        public string Title{get;set; }="";
        public string Description{get;set; }="";
        public Priority Priority{get;set; }=Priority.Low;
        public Category Category{get;set; }=Category.Other; 
        public Status Status{get;set;}=Status.NotStarted;
        public DateTime? DeadLine{get;set; }
        public int? EventId {get;set; }

    }
      
}
