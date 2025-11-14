using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    public class Meeting
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Name { get; set; }    
        public Meeting(DateTime fromDate, DateTime toDate, string name)
        {
            FromDate = fromDate;
            ToDate = toDate;
            Name = name;
        }   
    }
}
